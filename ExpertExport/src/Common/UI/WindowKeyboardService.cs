using System;
using System.Windows;
using System.Windows.Input;
using InventorExport.Engines;

namespace InventorExport.UI;

public static class WindowKeyboardService
{
    private static bool _initialized;

    public static void Initialize()
    {
        if (_initialized)
            return;
        EventManager.RegisterClassHandler(
            typeof(Window),
            Keyboard.PreviewKeyDownEvent,
            new KeyEventHandler(OnPreviewKeyDown),
            handledEventsToo: true);
        _initialized = true;
    }

    private static void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F1 && sender is Window helpWindow)
        {
            e.Handled = true;
            try { HelpService.Open(); }
            catch (Exception ex)
            {
                MessageBox.Show(helpWindow, "Help could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return;
        }

        if (e.Key != Key.Escape || sender is not Window window)
            return;
        e.Handled = true;
        window.Close();
    }
}