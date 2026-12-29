using System;
using System.IO;
using System.Threading;
using ExpertExport.Common.UI;
using InventorExport.Engines.Feedback;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class FeedbackImageProcessorTests
{
    [Fact]
    public void OversizedImageHeaderIsRejectedBeforePixelAllocation()
    {
        RunOnSta(() =>
        {
            var root = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "ExpertExport-FeedbackSecurity", Guid.NewGuid().ToString("N"))).FullName;
            try
            {
                var path = Path.Combine(root, "huge.png");
                File.WriteAllBytes(path, CreateHeaderOnlyPng(20_000, 20_000));

                var error = Record.Exception(() => FeedbackImageProcessor.SanitizeFile(path));

                Assert.NotNull(error);
                Assert.Contains("too large", error!.Message, StringComparison.OrdinalIgnoreCase);
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        });
    }

    private static void RunOnSta(Action action)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { error = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error is not null) throw error;
    }

    private static byte[] CreateHeaderOnlyPng(int width, int height)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
        var ihdr = new byte[13];
        ihdr[0] = (byte)(width >> 24);
        ihdr[1] = (byte)(width >> 16);
        ihdr[2] = (byte)(width >> 8);
        ihdr[3] = (byte)width;
        ihdr[4] = (byte)(height >> 24);
        ihdr[5] = (byte)(height >> 16);
        ihdr[6] = (byte)(height >> 8);
        ihdr[7] = (byte)height;
        ihdr[8] = 8;
        ihdr[9] = 6;
        WriteChunk(writer, "IHDR", ihdr);
        WriteChunk(writer, "IEND", Array.Empty<byte>());
        return stream.ToArray();
    }

    private static void WriteChunk(BinaryWriter writer, string type, byte[] data)
    {
        var length = data.Length;
        writer.Write(new byte[] { (byte)(length >> 24), (byte)(length >> 16), (byte)(length >> 8), (byte)length });
        var typeBytes = System.Text.Encoding.ASCII.GetBytes(type);
        writer.Write(typeBytes);
        writer.Write(data);
        var crc = Crc32(typeBytes, data);
        writer.Write(new byte[] { (byte)(crc >> 24), (byte)(crc >> 16), (byte)(crc >> 8), (byte)crc });
    }

    private static uint Crc32(byte[] type, byte[] data)
    {
        uint crc = 0xFFFFFFFF;
        foreach (var value in type)
        {
            crc ^= value;
            for (var bit = 0; bit < 8; bit++)
                crc = (crc >> 1) ^ (0xEDB88320u & (uint)-(int)(crc & 1));
        }
        foreach (var value in data)
        {
            crc ^= value;
            for (var bit = 0; bit < 8; bit++)
                crc = (crc >> 1) ^ (0xEDB88320u & (uint)-(int)(crc & 1));
        }
        return crc ^ 0xFFFFFFFF;
    }
}
