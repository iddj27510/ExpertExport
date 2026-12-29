using System;
using System.Windows;
using InventorExport.Core;
using InventorExport.UI.Accessibility;
using InventorExport.UI.Localization;

namespace InventorExport.UI;

public partial class OnboardingWindow : Window
{
    private readonly UserSettings _settings;
    private bool _choiceSaved;

    public OnboardingWindow(Window owner, UserSettings settings)
    {
        InitializeComponent();
        InventorExport.UI.InventorThemeService.Apply(this);
        Owner = owner ?? Application.Current?.MainWindow;
        _settings = settings;
        Closed += OnClosed;
        Loaded += (_, _) =>
        {
            LocalizationService.Apply(this);
            AccessibilityService.Apply(this);
        };
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        SaveOnboardingChoice();
        Close();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        SaveOnboardingChoice();
    }

    private void SaveOnboardingChoice()
    {
        if (_choiceSaved)
            return;
        _choiceSaved = true;
        _settings.SetValue("User", "OnboardingCompleted", ShowOnStartupCheck.IsChecked != true);
        _settings.Save();
    }
}