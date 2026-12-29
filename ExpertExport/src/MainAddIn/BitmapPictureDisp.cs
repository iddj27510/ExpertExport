using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using stdole;

namespace InventorExport.AddIn;

/// <summary>Creates native OLE icon picture objects for Inventor ribbon icons.</summary>
public static class BitmapPictureDisp
{
    private const int PictureTypeIcon = 3;
    private static readonly Guid PictureDispIid = typeof(IPictureDisp).GUID;
    private static readonly List<IPictureDisp> RetainedPictures = new();

    [DllImport("OleAut32.dll", EntryPoint = "OleCreatePictureIndirect", ExactSpelling = true, PreserveSig = false)]
    private static extern IPictureDisp OleCreatePictureIndirect(
        PictDesc.Icon pictureDescription,
        ref Guid interfaceId,
        [MarshalAs(UnmanagedType.Bool)] bool ownPicture);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr iconHandle);

    public static IPictureDisp Create(Bitmap bitmap, int size)
    {
        if (bitmap is null) throw new ArgumentNullException(nameof(bitmap));
        if (size <= 0) throw new ArgumentOutOfRangeException(nameof(size));

        using var resized = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(resized))
        {
            graphics.CompositingMode = CompositingMode.SourceCopy;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.DrawImage(bitmap, new Rectangle(0, 0, size, size));
        }

        return CreateCore(resized);
    }

    private static IPictureDisp CreateCore(Bitmap bitmap)
    {
        var iconHandle = bitmap.GetHicon();
        try
        {
            var description = new PictDesc.Icon(iconHandle);
            var interfaceId = PictureDispIid;
            var picture = OleCreatePictureIndirect(description, ref interfaceId, true);
            if (picture is null)
                throw new InvalidOperationException("OleCreatePictureIndirect returned no picture.");
            RetainedPictures.Add(picture);
            return picture;
        }
        catch
        {
            if (iconHandle != IntPtr.Zero)
                DestroyIcon(iconHandle);
            throw;
        }
    }

    private static class PictDesc
    {
        [StructLayout(LayoutKind.Sequential)]
        public sealed class Icon
        {
            public int Size;
            public int Type;
            public IntPtr IconHandle;
            public int Unused1;
            public int Unused2;

            public Icon(IntPtr iconHandle)
            {
                Size = Marshal.SizeOf(typeof(Icon));
                Type = PictureTypeIcon;
                IconHandle = iconHandle;
                Unused1 = 0;
                Unused2 = 0;
            }
        }
    }
}