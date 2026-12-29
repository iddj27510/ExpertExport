using System.Drawing;
using System.Windows.Forms;
using stdole;

namespace SmartVisibility.Internal.Commands
{
    public class IconHelper : AxHost
    {
        public IconHelper() : base("00000000-0000-0000-0000-000000000000") { }

        public static IPictureDisp ConvertImageToPictureDisp(Image image)
        {
            return (IPictureDisp)GetIPictureDispFromPicture(image);
        }
    }
}
