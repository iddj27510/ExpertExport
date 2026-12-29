using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using InventorExport.Core.Platform;
using InventorExport.Engines.Feedback;

namespace ExpertExport.Common.UI;

internal static class FeedbackImageProcessor
{
    public static FeedbackAttachment SanitizeFile(string path)
    {
        using var stream = FileAccessPolicy.OpenRead(SafePath.GetFullPath(path));
        var validation = FeedbackAttachmentPolicy.ValidateStream(stream, Path.GetExtension(path));
        if (!validation.Success) throw new InvalidOperationException(validation.Message);
        return Sanitize(stream, Path.GetFileName(path));
    }

    public static FeedbackAttachment SanitizeScreenshot(BitmapSource screenshot)
    {
        if (screenshot is null) throw new ArgumentNullException(nameof(screenshot));
        if ((long)screenshot.PixelWidth * screenshot.PixelHeight > FeedbackAttachmentPolicy.MaxImagePixels)
            throw new InvalidOperationException("The image dimensions are too large to process safely.");
        using var stream = new MemoryStream();
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(screenshot));
        encoder.Save(stream);
        stream.Position = 0;
        return Sanitize(stream, "screenshot.png");
    }

    private static FeedbackAttachment Sanitize(Stream stream, string originalFileName)
    {
        stream.Position = 0;
        var header = new byte[24];
        var headerRead = stream.Read(header, 0, header.Length);
        stream.Position = 0;
        if (headerRead == header.Length)
        {
            var headerValidation = FeedbackAttachmentPolicy.ValidatePngHeader(header);
            if (!headerValidation.Success) throw new InvalidOperationException(headerValidation.Message);
        }

        BitmapDecoder decoder;
        try
        {
            stream.Position = 0;
            decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.None);
            if (decoder.Frames.Count == 0) throw new InvalidOperationException("The selected image has no frames.");
            var metadataFrame = decoder.Frames[0];
            if (metadataFrame.PixelWidth <= 0 || metadataFrame.PixelHeight <= 0)
                throw new InvalidOperationException("The selected image has invalid dimensions.");
            if ((long)metadataFrame.PixelWidth * metadataFrame.PixelHeight > FeedbackAttachmentPolicy.MaxImagePixels)
                throw new InvalidOperationException("The image dimensions are too large to process safely.");
        }
        catch (Exception ex) when (ex is IOException or FileFormatException or InvalidOperationException or System.Runtime.InteropServices.COMException or NotSupportedException)
        {
            throw new InvalidOperationException("The selected image is corrupt or uses an unsupported codec.", ex);
        }
        BitmapFrame frame;
        try
        {
            frame = BitmapFrame.Create(decoder.Frames[0]);
        }
        catch (Exception ex) when (ex is IOException or FileFormatException or InvalidOperationException or System.Runtime.InteropServices.COMException or NotSupportedException)
        {
            throw new InvalidOperationException("The selected image is corrupt or uses an unsupported codec.", ex);
        }
        var width = frame.PixelWidth;
        var height = frame.PixelHeight;
        if (width <= 0 || height <= 0) throw new InvalidOperationException("The selected image has invalid dimensions.");
        if ((long)width * height > FeedbackAttachmentPolicy.MaxImagePixels) throw new InvalidOperationException("The image dimensions are too large to process safely.");

        var scale = Math.Min(1.0, Math.Min(
            (double)FeedbackAttachmentPolicy.MaxImageDimension / width,
            (double)FeedbackAttachmentPolicy.MaxImageDimension / height));
        var outputWidth = Math.Max(1, (int)Math.Round(width * scale));
        var outputHeight = Math.Max(1, (int)Math.Round(height * scale));
        var converted = new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);
        var resized = new TransformedBitmap(converted, new ScaleTransform(scale, scale));
        resized.Freeze();
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(resized));
        using var output = new MemoryStream();
        encoder.Save(output);
        var content = output.ToArray();
        var validation = FeedbackAttachmentPolicy.ValidateBytes("sanitized.png", content);
        if (!validation.Success) throw new InvalidOperationException(validation.Message);
        return new FeedbackAttachment
        {
            OriginalFileName = originalFileName,
            NeutralFileName = string.Empty,
            Content = content,
            PixelWidth = outputWidth,
            PixelHeight = outputHeight,
            WasResized = scale < 1.0,
            MetadataStripped = true
        };
    }
}