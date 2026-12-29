using System.Windows;

namespace InventorExport.UI;

public partial class QueueWindow : Window
{
    private readonly DataGridColumnSizer _columnSizer;

    public QueueWindow()
    {
        InitializeComponent();
        InventorExport.UI.InventorThemeService.Apply(this);
        _columnSizer = new DataGridColumnSizer(QueueGrid);
        _columnSizer.Attach();
        Closed += (_, _) => _columnSizer.Dispose();
    }
}