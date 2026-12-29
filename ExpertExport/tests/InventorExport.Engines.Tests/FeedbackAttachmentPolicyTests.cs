using System;
using System.IO;
using System.Linq;
using InventorExport.Core;
using InventorExport.Engines.Feedback;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class FeedbackAttachmentPolicyTests
{
    private static byte[] PngPrefix() => new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00 };

    private static byte[] PngHeader(int width, int height)
    {
        var content = new byte[24];
        Array.Copy(PngPrefix(), content, 8);
        content[8] = 0; content[9] = 0; content[10] = 0; content[11] = 13;
        content[12] = (byte)'I'; content[13] = (byte)'H'; content[14] = (byte)'D'; content[15] = (byte)'R';
        content[16] = (byte)(width >> 24); content[17] = (byte)(width >> 16); content[18] = (byte)(width >> 8); content[19] = (byte)width;
        content[20] = (byte)(height >> 24); content[21] = (byte)(height >> 16); content[22] = (byte)(height >> 8); content[23] = (byte)height;
        return content;
    }

    [Fact]
    public void OversizedPngHeaderIsRejectedBeforeDecode()
    {
        var result = FeedbackAttachmentPolicy.ValidatePngHeader(PngHeader(20_000, 20_000));

        Assert.False(result.Success);
        Assert.Equal("IMAGE_TOO_LARGE", result.Code);
        Assert.Contains("too large", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ValidPngHeaderIsAccepted()
    {
        Assert.True(FeedbackAttachmentPolicy.ValidatePngHeader(PngHeader(1920, 1080)).Success);
    }

    [Theory]
    [InlineData("image.png")]
    [InlineData("image.jpg")]
    [InlineData("image.jpeg")]
    [InlineData("image.bmp")]
    public void AllowedExtensionsAreAcceptedWhenSignatureMatches(string name)
    {
        var bytes = name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? PngPrefix() : name.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase) ? new byte[] { 0x42, 0x4D, 0, 0 } : new byte[] { 0xFF, 0xD8, 0xFF, 0, 0 };
        Assert.True(FeedbackAttachmentPolicy.ValidateBytes(name, bytes).Success);
    }

    [Theory]
    [InlineData("model.ipt")]
    [InlineData("drawing.dxf")]
    [InlineData("archive.zip")]
    [InlineData("program.exe")]
    public void NonImageExtensionsAreRejected(string name)
    {
        Assert.False(FeedbackAttachmentPolicy.ValidateBytes(name, PngPrefix()).Success);
    }

    [Fact]
    public void ExtensionAndSignatureMismatchIsRejected()
    {
        Assert.False(FeedbackAttachmentPolicy.ValidateBytes("fake.png", new byte[] { 0x42, 0x4D, 0, 0 }).Success);
    }

    [Fact]
    public void PathTraversalNamesAreRejected()
    {
        var result = FeedbackAttachmentPolicy.ValidateBytes(@"..\escape.png", PngPrefix());
        Assert.False(result.Success);
        Assert.Equal("FILE_NAME", result.Code);
    }

    [Fact]
    public void CombinedSizeLimitIsEnforced()
    {
        var content = new byte[(int)(FeedbackAttachmentPolicy.MaxTotalBytes / 3) + 1];
        Array.Copy(PngPrefix(), content, PngPrefix().Length);
        var attachments = new[]
        {
            new FeedbackAttachment { OriginalFileName = "one.png", Content = content },
            new FeedbackAttachment { OriginalFileName = "two.png", Content = content },
            new FeedbackAttachment { OriginalFileName = "three.png", Content = content }
        };
        var result = FeedbackAttachmentPolicy.ValidateSet(attachments);
        Assert.False(result.Success);
        Assert.Equal("TOTAL_TOO_LARGE", result.Code);
        Assert.Contains($"{FeedbackAttachmentPolicy.MaxTotalBytes / RuntimeDefaults.BytesPerMegabyte} MB", result.Message);
    }
    [Fact]
    public void SixthAttachmentIsRejected()
    {
        var attachments = new FeedbackAttachment[6];
        for (var i = 0; i < attachments.Length; i++) attachments[i] = new FeedbackAttachment { OriginalFileName = "image.png", Content = PngPrefix() };
        var result = FeedbackAttachmentPolicy.ValidateSet(attachments);
        Assert.False(result.Success);
        Assert.Equal("TOO_MANY_FILES", result.Code);
    }

    [Fact]
    public void OversizedSingleAttachmentIsRejected()
    {
        var content = new byte[FeedbackAttachmentPolicy.MaxBytesPerFile + 1];
        Array.Copy(PngPrefix(), content, PngPrefix().Length);
        var result = FeedbackAttachmentPolicy.ValidateBytes("large.png", content);
        Assert.False(result.Success);
        Assert.Equal("FILE_TOO_LARGE", result.Code);
        Assert.Contains($"{FeedbackAttachmentPolicy.MaxBytesPerFile / RuntimeDefaults.BytesPerMegabyte} MB", result.Message);
    }

    [Fact]
    public void EmptyContentIsRejected()
    {
        var result = FeedbackAttachmentPolicy.ValidateBytes("image.png", Array.Empty<byte>());
        Assert.False(result.Success);
        Assert.Equal("FILE_EMPTY", result.Code);
    }

    [Fact]
    public void MissingFileNameIsRejected()
    {
        var result = FeedbackAttachmentPolicy.ValidateBytes(string.Empty, PngPrefix());
        Assert.False(result.Success);
        Assert.Equal("FILE_NAME", result.Code);
    }

    [Fact]
    public void ExactlyFiveAttachmentsAreAccepted()
    {
        var attachments = Enumerable.Range(0, FeedbackAttachmentPolicy.MaxFiles)
            .Select(index => new FeedbackAttachment { OriginalFileName = "image.png", Content = PngPrefix() })
            .ToArray();
        Assert.True(FeedbackAttachmentPolicy.ValidateSet(attachments).Success);
    }

    [Fact]
    public void ExactlyPerFileLimitIsAccepted()
    {
        var content = new byte[FeedbackAttachmentPolicy.MaxBytesPerFile];
        Array.Copy(PngPrefix(), content, PngPrefix().Length);
        Assert.True(FeedbackAttachmentPolicy.ValidateBytes("limit.png", content).Success);
    }

    [Fact]
    public void ExactlyTotalLimitIsAccepted()
    {
        var perFile = (int)(FeedbackAttachmentPolicy.MaxTotalBytes / FeedbackAttachmentPolicy.MaxFiles);
        var attachments = Enumerable.Range(0, FeedbackAttachmentPolicy.MaxFiles)
            .Select(_ =>
            {
                var content = new byte[perFile];
                Array.Copy(PngPrefix(), content, PngPrefix().Length);
                return new FeedbackAttachment { OriginalFileName = "image.png", Content = content };
            })
            .ToArray();
        Assert.True(FeedbackAttachmentPolicy.ValidateSet(attachments).Success);
    }

    [Fact]
    public void NeutralPngNameRejectsJpegContent()
    {
        var attachment = new FeedbackAttachment
        {
            OriginalFileName = "photo.jpg",
            NeutralFileName = "image-001.png",
            Content = new byte[] { 0xFF, 0xD8, 0xFF, 0, 0 }
        };
        var result = FeedbackAttachmentPolicy.ValidateSet(new[] { attachment });
        Assert.False(result.Success);
        Assert.Equal("FILE_SIGNATURE", result.Code);
    }

    [Fact]
    public void ValidateStreamAcceptsMatchingPngAndRewinds()
    {
        using var stream = new MemoryStream(PngPrefix(), writable: false);
        stream.Position = stream.Length;

        var result = FeedbackAttachmentPolicy.ValidateStream(stream, ".png");

        Assert.True(result.Success);
        Assert.Equal(0, stream.Position);
    }

    [Fact]
    public void ValidateStreamRejectsExtensionContentMismatch()
    {
        using var stream = new MemoryStream(PngPrefix(), writable: false);

        var result = FeedbackAttachmentPolicy.ValidateStream(stream, ".jpg");

        Assert.False(result.Success);
        Assert.Equal("FILE_SIGNATURE", result.Code);
    }

    [Fact]
    public void ValidateStreamRejectsEmptyContent()
    {
        using var stream = new MemoryStream(Array.Empty<byte>(), writable: false);

        var result = FeedbackAttachmentPolicy.ValidateStream(stream, ".png");

        Assert.False(result.Success);
        Assert.Equal("FILE_EMPTY", result.Code);
    }

    [Fact]
    public void NeutralNamesAreDeterministic()
    {
        Assert.Equal("image-001.png", FeedbackAttachmentPolicy.NeutralName(1));
        Assert.Equal("image-005.png", FeedbackAttachmentPolicy.NeutralName(5));
    }
}