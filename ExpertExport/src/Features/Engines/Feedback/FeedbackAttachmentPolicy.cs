using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using InventorExport.Core;
using InventorExport.Core.Platform;

namespace InventorExport.Engines.Feedback;

public static class FeedbackAttachmentPolicy
{
    public const int MaxFiles = 5;
    public const long MaxBytesPerFile = 10L * RuntimeDefaults.BytesPerMegabyte;
    public const long MaxTotalBytes = 25L * RuntimeDefaults.BytesPerMegabyte;
    public const int MaxImageDimension = 2560;
    public const int MaxImagePixels = 100_000_000;

    private const string PngExtension = ".png";
    private const string JpgExtension = ".jpg";
    private const string JpegExtension = ".jpeg";
    private const string BmpExtension = ".bmp";
    private static string FileTooLargeMessage => $"Each image must be {MaxBytesPerFile / RuntimeDefaults.BytesPerMegabyte} MB or smaller.";
    private static string TotalTooLargeMessage => $"The combined image size must be {MaxTotalBytes / RuntimeDefaults.BytesPerMegabyte} MB or smaller.";

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        PngExtension, JpgExtension, JpegExtension, BmpExtension
    };

    public static FeedbackAttachmentValidation ValidateFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return FeedbackAttachmentValidation.Fail("FILE_REQUIRED", "An image file is required.");
        if (!File.Exists(path)) return FeedbackAttachmentValidation.Fail("FILE_MISSING", "The selected image file does not exist.");
        try
        {
            using var stream = FileAccessPolicy.OpenRead(SafePath.GetFullPath(path));
            return ValidateStream(stream, Path.GetExtension(path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return FeedbackAttachmentValidation.Fail("FILE_READ", "The image file could not be read: " + ex.Message);
        }
    }

    public static FeedbackAttachmentValidation ValidateStream(Stream stream, string extension)
    {
        if (stream is null) throw new ArgumentNullException(nameof(stream));
        if (!stream.CanRead) return FeedbackAttachmentValidation.Fail("FILE_READ", "The image stream is not readable.");
        if (stream.Length <= 0) return FeedbackAttachmentValidation.Fail("FILE_EMPTY", "The image file is empty.");
        if (stream.Length > MaxBytesPerFile) return FeedbackAttachmentValidation.Fail("FILE_TOO_LARGE", FileTooLargeMessage);
        if (!AllowedExtensions.Contains(extension))
            return FeedbackAttachmentValidation.Fail("FILE_TYPE", "Only PNG, JPG, JPEG and BMP images are allowed.");
        stream.Position = 0;
        var validation = ValidateMagicBytes(stream, extension);
        stream.Position = 0;
        return validation;
    }

    public static FeedbackAttachmentValidation ValidateBytes(string originalFileName, byte[] content)
    {
        if (content is null || content.Length == 0) return FeedbackAttachmentValidation.Fail("FILE_EMPTY", "The image is empty.");
        var nameValidation = ValidateName(originalFileName);
        if (!nameValidation.Success) return nameValidation;
        var extension = Path.GetExtension(originalFileName ?? string.Empty);
        if (!AllowedExtensions.Contains(extension))
            return FeedbackAttachmentValidation.Fail("FILE_TYPE", "Only PNG, JPG, JPEG and BMP images are allowed.");
        if (content.Length > MaxBytesPerFile) return FeedbackAttachmentValidation.Fail("FILE_TOO_LARGE", FileTooLargeMessage);
        using var stream = new MemoryStream(content, writable: false);
        return ValidateMagicBytes(stream, extension);
    }
    public static FeedbackAttachmentValidation ValidateSet(IEnumerable<FeedbackAttachment> attachments)
    {
        var list = (attachments ?? throw new ArgumentNullException(nameof(attachments))).ToList();
        if (list.Count > MaxFiles) return FeedbackAttachmentValidation.Fail("TOO_MANY_FILES", $"A maximum of {MaxFiles} images is allowed.");
        long total = 0;
        foreach (var attachment in list)
        {
            if (attachment is null) return FeedbackAttachmentValidation.Fail("FILE_REQUIRED", "The attachment list contains an invalid item.");
            if (!string.IsNullOrWhiteSpace(attachment.OriginalFileName))
            {
                var nameValidation = ValidateName(attachment.OriginalFileName);
                if (!nameValidation.Success) return nameValidation;
            }
            if (attachment.Content is null || attachment.Content.Length == 0)
                return FeedbackAttachmentValidation.Fail("FILE_EMPTY", "One or more images are empty.");
            if (attachment.Content.Length > MaxBytesPerFile)
                return FeedbackAttachmentValidation.Fail("FILE_TOO_LARGE", FileTooLargeMessage);
            total += attachment.Content.Length;
            if (total > MaxTotalBytes)
                return FeedbackAttachmentValidation.Fail("TOTAL_TOO_LARGE", TotalTooLargeMessage);
            var neutralName = attachment.NeutralFileName ?? string.Empty;
            var validationName = !string.IsNullOrWhiteSpace(neutralName) && neutralName.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                ? neutralName
                : attachment.OriginalFileName;            var validation = ValidateBytes(validationName, attachment.Content);
            if (!validation.Success) return validation;
        }
        return FeedbackAttachmentValidation.Ok();
    }
    public static FeedbackAttachmentValidation ValidatePngHeader(byte[] content)
    {
        if (content is null || content.Length < 24 ||
            content[0] != 0x89 || content[1] != 0x50 || content[2] != 0x4E || content[3] != 0x47 ||
            content[4] != 0x0D || content[5] != 0x0A || content[6] != 0x1A || content[7] != 0x0A)
            return FeedbackAttachmentValidation.Ok();
        var chunkLength = ((long)content[8] << 24) | ((long)content[9] << 16) | ((long)content[10] << 8) | content[11];
        if (chunkLength != 13 || content[12] != (byte)'I' || content[13] != (byte)'H' || content[14] != (byte)'D' || content[15] != (byte)'R')
            return FeedbackAttachmentValidation.Ok();
        var width = ((int)content[16] << 24) | ((int)content[17] << 16) | ((int)content[18] << 8) | content[19];
        var height = ((int)content[20] << 24) | ((int)content[21] << 16) | ((int)content[22] << 8) | content[23];
        if (width <= 0 || height <= 0)
            return FeedbackAttachmentValidation.Fail("IMAGE_DIMENSIONS", "The selected image has invalid dimensions.");
        if ((long)width * height > MaxImagePixels)
            return FeedbackAttachmentValidation.Fail("IMAGE_TOO_LARGE", "The image dimensions are too large to process safely.");
        return FeedbackAttachmentValidation.Ok();
    }

    private static FeedbackAttachmentValidation ValidateName(string? originalFileName)
    {
        if (originalFileName is null || string.IsNullOrWhiteSpace(originalFileName))
            return FeedbackAttachmentValidation.Fail("FILE_NAME", "An image file name is required.");
        if (originalFileName.IndexOf('/') >= 0 || originalFileName.IndexOf((char)92) >= 0 ||
            originalFileName.IndexOf(':') >= 0 || originalFileName is "." or "..")
            return FeedbackAttachmentValidation.Fail("FILE_NAME", "Image file names must not contain paths or traversal.");
        return FeedbackAttachmentValidation.Ok();
    }
    public static string NeutralName(int ordinal)
    {
        if (ordinal < 1 || ordinal > MaxFiles) throw new ArgumentOutOfRangeException(nameof(ordinal));
        return "image-" + ordinal.ToString("000", System.Globalization.CultureInfo.InvariantCulture) + PngExtension;
    }

    private static FeedbackAttachmentValidation ValidateMagicBytes(Stream stream, string extension)
    {
        var prefix = new byte[8];
        var read = stream.Read(prefix, 0, prefix.Length);
        var png = read >= 8 && prefix[0] == 0x89 && prefix[1] == 0x50 && prefix[2] == 0x4E && prefix[3] == 0x47 && prefix[4] == 0x0D && prefix[5] == 0x0A && prefix[6] == 0x1A && prefix[7] == 0x0A;
        var jpg = read >= 3 && prefix[0] == 0xFF && prefix[1] == 0xD8 && prefix[2] == 0xFF;
        var bmp = read >= 2 && prefix[0] == 0x42 && prefix[1] == 0x4D;
        var valid = extension.Equals(PngExtension, StringComparison.OrdinalIgnoreCase) ? png
            : extension.Equals(JpgExtension, StringComparison.OrdinalIgnoreCase) || extension.Equals(JpegExtension, StringComparison.OrdinalIgnoreCase) ? jpg
            : extension.Equals(BmpExtension, StringComparison.OrdinalIgnoreCase) ? bmp
            : false;
        return valid
            ? FeedbackAttachmentValidation.Ok()
            : FeedbackAttachmentValidation.Fail("FILE_SIGNATURE", "The file extension and image content do not match a supported PNG, JPG or BMP image.");
    }
}