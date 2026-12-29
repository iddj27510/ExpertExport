using System;
using System.Windows;
using InventorExport.Core;

namespace InventorExport.UI;

public partial class LicenseWindow : Window
{
    private readonly EntitlementService _entitlements;

    public LicenseWindow(Window? owner, EntitlementService entitlements)
    {
        _entitlements = entitlements ?? throw new ArgumentNullException(nameof(entitlements));
        InitializeComponent();
        if (owner is not null) Owner = owner;
        InventorThemeService.Apply(this);
        Localization.LocalizationService.Apply(this);
        RefreshStatus();
        _entitlements.Changed += OnEntitlementsChanged;
        Closed += OnClosed;
    }

    private void ActivateButton_Click(object sender, RoutedEventArgs e)
    {
        var result = _entitlements.Activate(LicenseKeyTextBox.Text);
        StatusTextBlock.Text = result.Message;
        if (result.IsValid)
        {
            LicenseKeyTextBox.Clear();
            RefreshStatus();
        }
    }

    private void RemoveButton_Click(object sender, RoutedEventArgs e)
    {
        var confirmation = MessageBox.Show(this,
            "Remove the Pro licence and return to Free? Your settings, history and export data will not be deleted.",
            "Expert Export", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirmation != MessageBoxResult.Yes) return;
        _entitlements.Deactivate();
        LicenseKeyTextBox.Clear();
        RefreshStatus();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

    private void OnEntitlementsChanged(object? sender, EventArgs e) => RefreshStatus();

    private void OnClosed(object? sender, EventArgs e)
    {
        _entitlements.Changed -= OnEntitlementsChanged;
    }

    private void RefreshStatus()
    {
        StatusTextBlock.Text = _entitlements.StatusMessage;
        DetailsTextBlock.Text = _entitlements.GetSupportSummary();
        RemoveButton.IsEnabled = !string.IsNullOrWhiteSpace(_entitlements.LicenseId) ||
                                 _entitlements.Status is LicenseStatus.InvalidSignature or LicenseStatus.MachineMismatch or LicenseStatus.ClockRollback;
    }
}
