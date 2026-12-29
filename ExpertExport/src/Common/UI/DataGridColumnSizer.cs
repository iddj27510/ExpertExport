using InventorExport.Engines;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace InventorExport.UI;

/// <summary>
/// Keeps DataGrid rows and columns auto-sized after content changes and completed operations.
/// Manual row and column resizing is disabled so the grid always returns to content-based sizing.
/// </summary>
internal sealed class DataGridColumnSizer : IDisposable
{
    private static readonly TimeSpan SettleDebounce = TimeSpan.FromMilliseconds(RuntimeLimits.DataGridSettleDebounceMilliseconds);

    private readonly DataGrid _grid;
    private readonly DispatcherTimer _refreshTimer;
    private readonly HashSet<INotifyPropertyChanged> _observedItems = new();
    private ScrollViewer? _gridScrollViewer;
    private INotifyCollectionChanged? _observedCollection;
    private bool _allowShrink = true;
    private bool _isAttached;
    private bool _isDisposed;
    private bool _isApplyingLayout;

    public DataGridColumnSizer(DataGrid grid)
    {
        _grid = grid ?? throw new ArgumentNullException(nameof(grid));
        _grid.CanUserResizeColumns = false;
        _grid.CanUserResizeRows = false;
        _grid.RowHeight = double.NaN;
        _refreshTimer = new DispatcherTimer
        {
            Interval = SettleDebounce
        };
        _refreshTimer.Tick += (_, _) =>
        {
            _refreshTimer.Stop();
            ApplyColumnWidths();
        };
    }

    public void Attach()
    {
        if (_isAttached || _isDisposed)
            return;

        _isAttached = true;
        _grid.Loaded += OnGridLoaded;
        _grid.Unloaded += OnGridUnloaded;
        _grid.DataContextChanged += OnGridDataContextChanged;
        _grid.SizeChanged += OnGridSizeChanged;

        if (_grid.IsLoaded)
        {
            AttachScrollViewer();
            AttachItems();
            RequestSettle();
        }
    }

    public void RequestSettle(bool allowShrink = true)
    {
        if (_isDisposed || !_isAttached)
            return;

        _allowShrink = allowShrink;
        _refreshTimer.Stop();
        _refreshTimer.Start();
    }

    private void OnGridLoaded(object sender, RoutedEventArgs e)
    {
        AttachScrollViewer();
        AttachItems();
        RequestSettle();
    }

    private void AttachScrollViewer()
    {
        if (_gridScrollViewer is not null)
            return;

        _gridScrollViewer = FindVisualChildren<ScrollViewer>(_grid).FirstOrDefault();
        if (_gridScrollViewer is not null)
            _gridScrollViewer.ScrollChanged += OnGridScrollChanged;
    }

    private void OnGridUnloaded(object sender, RoutedEventArgs e)
    {
        _refreshTimer.Stop();
    }

    private void OnGridDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        AttachItems();
        RequestSettle();
    }

    private void OnGridSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_isApplyingLayout)
            return;

        RequestSettle(allowShrink: false);
    }

    private void AttachItems()
    {
        DetachItems();

        if (_grid.ItemsSource is INotifyCollectionChanged collection)
        {
            _observedCollection = collection;
            collection.CollectionChanged += OnItemsChanged;
        }

        RefreshObservedItems();
    }

    private void RefreshObservedItems()
    {
        foreach (var item in _observedItems)
            item.PropertyChanged -= OnItemPropertyChanged;

        _observedItems.Clear();

        if (_grid.ItemsSource is not IEnumerable items)
            return;

        foreach (var item in items)
        {
            if (item is not INotifyPropertyChanged observable)
                continue;

            _observedItems.Add(observable);
            observable.PropertyChanged += OnItemPropertyChanged;
        }
    }

    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RefreshObservedItems();
        RequestSettle();
    }

    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        RequestSettle();
    }

    private void OnGridScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (_isApplyingLayout)
            return;

        if (Math.Abs(e.VerticalChange) < 0.1 && Math.Abs(e.HorizontalChange) < 0.1)
            return;

        RequestSettle(allowShrink: false);
    }

    private void ApplyColumnWidths()
    {
        if (_isDisposed || !_grid.IsVisible || _grid.Visibility != Visibility.Visible)
            return;

        _grid.UpdateLayout();

        var cellsByColumn = FindVisualChildren<DataGridCell>(_grid)
            .Where(cell => cell.IsVisible && cell.Column is not null)
            .Select(cell => (Cell: cell, Column: cell.Column!))
            .GroupBy(item => item.Column)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Cell).ToList());

        _isApplyingLayout = true;
        try
        {
            foreach (var column in _grid.Columns)
            {
                if (column.Visibility != Visibility.Visible)
                    continue;

                var desired = MeasureColumn(column, cellsByColumn);
                desired = Math.Max(column.MinWidth, Math.Min(column.MaxWidth, desired));

                if (double.IsNaN(desired) || double.IsInfinity(desired))
                    continue;

                if (Math.Abs(column.ActualWidth - desired) < 1.0)
                    continue;

                if (!_allowShrink && desired < column.ActualWidth)
                    continue;

                column.Width = new DataGridLength(desired, DataGridLengthUnitType.Pixel);
            }

            ApplyRowHeights();
            _grid.UpdateLayout();
        }
        finally
        {
            _isApplyingLayout = false;
        }
    }

    private void ApplyRowHeights()
    {
        _grid.RowHeight = double.NaN;

        foreach (var row in FindVisualChildren<DataGridRow>(_grid).Where(row => row.IsVisible))
            row.Height = double.NaN;
    }

    private double MeasureColumn(DataGridColumn column, IReadOnlyDictionary<DataGridColumn, List<DataGridCell>> cellsByColumn)
    {
        var desired = MeasureHeader(column);
        if (!cellsByColumn.TryGetValue(column, out var columnCells))
        {
            var headerOnlyPadding = GetCellHorizontalPadding(column);
            return Math.Ceiling(desired + headerOnlyPadding);
        }

        foreach (var cell in columnCells)
        {
            var text = GetCellText(cell);
            if (string.IsNullOrWhiteSpace(text))
                continue;

            var content = cell.Content as TextBlock ??
                          FindVisualChildren<TextBlock>(cell).FirstOrDefault();

            var fontFamily = content?.FontFamily ?? _grid.FontFamily;
            var fontSize = content?.FontSize ?? _grid.FontSize;
            var fontStyle = content?.FontStyle ?? FontStyles.Normal;
            var fontWeight = content?.FontWeight ?? FontWeights.Normal;
            var fontStretch = content?.FontStretch ?? FontStretches.Normal;

            desired = Math.Max(desired, MeasureText(text, fontFamily, fontSize, fontStyle, fontWeight, fontStretch));
            if (desired >= column.MaxWidth)
                break;
        }

        var cellPadding = GetCellHorizontalPadding(column);
        return Math.Ceiling(desired + cellPadding);
    }

    private double GetCellHorizontalPadding(DataGridColumn column)
    {
        var style = column.CellStyle ?? _grid.CellStyle;
        if (style is null)
            return 16;

        foreach (var setter in style.Setters)
        {
            if (setter is Setter typed &&
                typed.Property == DataGridCell.PaddingProperty &&
                typed.Value is Thickness thickness)
            {
                return thickness.Left + thickness.Right + 10;
            }
        }

        return 16;
    }

    private double MeasureHeader(DataGridColumn column)
    {
        var text = column.Header?.ToString() ?? string.Empty;
        var width = MeasureText(
            text,
            _grid.FontFamily,
            _grid.FontSize,
            FontStyles.Normal,
            FontWeights.SemiBold,
            FontStretches.Normal);

        // Space for header padding and the optional sort arrow.
        return width + 30;
    }

    private static double MeasureText(
        string text,
        FontFamily fontFamily,
        double fontSize,
        FontStyle fontStyle,
        FontWeight fontWeight,
        FontStretch fontStretch)
    {
        if (string.IsNullOrEmpty(text))
            return 0;

        var probe = new TextBlock
        {
            Text = text,
            FontFamily = fontFamily,
            FontSize = fontSize,
            FontStyle = fontStyle,
            FontWeight = fontWeight,
            FontStretch = fontStretch,
            TextWrapping = TextWrapping.NoWrap
        };

        probe.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return probe.DesiredSize.Width;
    }

    private static string GetCellText(DataGridCell cell)
    {
        if (cell.Content is TextBlock textBlock)
            return textBlock.Text;

        if (cell.Content is CheckBox)
            return string.Empty;

        if (cell.Content is ContentPresenter presenter)
        {
            if (presenter.Content is TextBlock presentedText)
                return presentedText.Text;

            return presenter.Content?.ToString() ?? string.Empty;
        }

        return cell.Content?.ToString() ?? string.Empty;
    }

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject root)
        where T : DependencyObject
    {
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var index = 0; index < count; index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if (child is T match)
                yield return match;

            foreach (var descendant in FindVisualChildren<T>(child))
                yield return descendant;
        }
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;
        _refreshTimer.Stop();
        _grid.Loaded -= OnGridLoaded;
        _grid.Unloaded -= OnGridUnloaded;
        _grid.DataContextChanged -= OnGridDataContextChanged;
        _grid.SizeChanged -= OnGridSizeChanged;

        if (_gridScrollViewer is not null)
            _gridScrollViewer.ScrollChanged -= OnGridScrollChanged;

        DetachItems();
    }

    private void DetachItems()
    {
        if (_observedCollection is not null)
        {
            _observedCollection.CollectionChanged -= OnItemsChanged;
            _observedCollection = null;
        }

        foreach (var item in _observedItems)
            item.PropertyChanged -= OnItemPropertyChanged;

        _observedItems.Clear();
    }
}