using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ExpertExport.Common.UI;

public partial class ScreenRegionSelectionWindow : Window
{
    private Point _start;
    private bool _isSelecting;

    public ScreenRegionSelectionWindow()
    {
        InitializeComponent();
        InventorExport.UI.InventorThemeService.Apply(this);
        Loaded += (_, _) =>
        {
            WindowState = WindowState.Maximized;
            Activate();
        };
    }

    internal ScreenCaptureService.Bounds? SelectedBounds { get; private set; }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _start = e.GetPosition(this);
        _isSelecting = true;
        SelectionBorder.Visibility = Visibility.Visible;
        UpdateSelection(e.GetPosition(this));
        CaptureMouse();
    }

    private void Window_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isSelecting)
            return;
        UpdateSelection(e.GetPosition(this));
    }

    private void Window_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isSelecting)
            return;

        var end = e.GetPosition(this);
        UpdateSelection(end);
        _isSelecting = false;
        ReleaseMouseCapture();

        var startScreen = PointToScreen(_start);
        var endScreen = PointToScreen(end);
        var left = (int)Math.Round(Math.Min(startScreen.X, endScreen.X));
        var top = (int)Math.Round(Math.Min(startScreen.Y, endScreen.Y));
        var width = (int)Math.Round(Math.Abs(endScreen.X - startScreen.X));
        var height = (int)Math.Round(Math.Abs(endScreen.Y - startScreen.Y));
        if (width >= 4 && height >= 4)
            SelectedBounds = new ScreenCaptureService.Bounds(left, top, width, height);
        DialogResult = true;
        Close();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape)
            return;
        SelectedBounds = null;
        DialogResult = false;
        Close();
    }

    private void UpdateSelection(Point current)
    {
        var left = Math.Min(_start.X, current.X);
        var top = Math.Min(_start.Y, current.Y);
        var width = Math.Abs(current.X - _start.X);
        var height = Math.Abs(current.Y - _start.Y);
        SelectionBorder.Margin = new Thickness(left, top, Math.Max(0, ActualWidth - left - width), Math.Max(0, ActualHeight - top - height));
    }
}
