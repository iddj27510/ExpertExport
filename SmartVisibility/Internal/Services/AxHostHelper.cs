using System.Drawing;
using System.Windows.Forms;

namespace SmartVisibility.Internal.Services;

// AxHost.GetIPictureDispFromPicture je protected static metoda.
// Kreiramo podklasu da bismo je pozvali.
public sealed class AxHostHelper : AxHost
{
    private AxHostHelper() : base(string.Empty) { }

    public static object GetIPictureDispFromImage(Image image)
    {
        return GetIPictureDispFromPicture(image);
    }
}
