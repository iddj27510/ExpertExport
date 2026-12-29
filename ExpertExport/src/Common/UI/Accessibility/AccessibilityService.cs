using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace InventorExport.UI.Accessibility;

public static class AccessibilityService
{
    private static readonly ConditionalWeakTable<DependencyObject, Dictionary<DependencyProperty, object?>> Originals = new();

    public static bool IsHighContrast => SystemParameters.HighContrast;

    public static void Apply(Window window)
    {
        if (window is null) return;
        window.UseLayoutRounding = true;
        window.SnapsToDevicePixels = true;
        ApplyTree(window);
    }

    public static void ApplyHighContrast(Window window) => ApplyTree(window, forceHighContrast: true);

    private static void ApplyTree(DependencyObject root, bool forceHighContrast = false)
    {
        var highContrast = forceHighContrast || SystemParameters.HighContrast;
        if (highContrast) ApplyElement(root);
        else RestoreElement(root);
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var index = 0; index < count; index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if (highContrast) ApplyElement(child);
            else RestoreElement(child);
            ApplyTree(child, highContrast);
        }
    }

    private static void ApplyElement(DependencyObject element)
    {
        switch (element)
        {
            case Window window:
                Set(window, Window.BackgroundProperty, SystemColors.WindowBrush);
                Set(window, Window.ForegroundProperty, SystemColors.WindowTextBrush);
                break;
            case TextBox textBox:
                Set(textBox, TextBox.BackgroundProperty, SystemColors.WindowBrush);
                Set(textBox, TextBox.ForegroundProperty, SystemColors.WindowTextBrush);
                Set(textBox, TextBox.BorderBrushProperty, SystemColors.ControlDarkBrush);
                break;
            case ButtonBase button:
                Set(button, Control.BackgroundProperty, SystemColors.ControlBrush);
                Set(button, Control.ForegroundProperty, SystemColors.ControlTextBrush);
                Set(button, Control.BorderBrushProperty, SystemColors.ControlDarkBrush);
                break;

            case ComboBox combo:
                Set(combo, Control.BackgroundProperty, SystemColors.WindowBrush);
                Set(combo, Control.ForegroundProperty, SystemColors.WindowTextBrush);
                Set(combo, Control.BorderBrushProperty, SystemColors.ControlDarkBrush);
                break;
            case DataGrid grid:
                Set(grid, DataGrid.BackgroundProperty, SystemColors.WindowBrush);
                Set(grid, DataGrid.ForegroundProperty, SystemColors.WindowTextBrush);
                Set(grid, DataGrid.BorderBrushProperty, SystemColors.ControlDarkBrush);
                break;
            case ListBox list:
                Set(list, ListBox.BackgroundProperty, SystemColors.WindowBrush);
                Set(list, ListBox.ForegroundProperty, SystemColors.WindowTextBrush);
                break;
            case Border border:
                Set(border, Border.BackgroundProperty, SystemColors.ControlBrush);
                Set(border, Border.BorderBrushProperty, SystemColors.ControlDarkBrush);
                break;
            case TextBlock text:
                Set(text, TextBlock.ForegroundProperty, SystemColors.WindowTextBrush);
                break;
            case ProgressBar progress:
                Set(progress, ProgressBar.BackgroundProperty, SystemColors.ControlBrush);
                Set(progress, ProgressBar.ForegroundProperty, SystemColors.HighlightBrush);
                break;
        }
    }

    private static void Set(DependencyObject element, DependencyProperty property, object? value)
    {
        var values = Originals.GetValue(element, static _ => new Dictionary<DependencyProperty, object?>());
        if (!values.ContainsKey(property)) values[property] = element.ReadLocalValue(property);
        element.SetValue(property, value);
    }

    private static void RestoreElement(DependencyObject element)
    {
        if (!Originals.TryGetValue(element, out var values)) return;
        foreach (var pair in values)
        {
            if (pair.Value == DependencyProperty.UnsetValue) element.ClearValue(pair.Key);
            else element.SetValue(pair.Key, pair.Value);
        }
        Originals.Remove(element);
    }
}