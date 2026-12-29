using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using InventorExport.Core;
using InventorExport.Engines;

namespace InventorExport.UI;

public partial class AutomationWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly AutomationProfileStore _profileStore;
    private readonly ScheduledExportStore _scheduleStore;
    private bool _loading;

    public AutomationWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        InventorExport.UI.InventorThemeService.Apply(this);
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        _profileStore = viewModel.AutomationProfiles;
        _scheduleStore = viewModel.ScheduledExports;
        ScheduleDate.SelectedDate = DateTime.Today;
        LoadProfiles();
        LoadSchedules();
        UpdateTierText();
        Closed += (_, _) => _viewModel.AutomationWindowClosed(this);
    }

    private void UpdateTierText()
    {
        TierText.Text = "ALL FEATURES AVAILABLE";
        TierText.SetResourceReference(TextBlock.ForegroundProperty, "EE.Success");
    }

    private void LoadProfiles()
    {
        _loading = true;
        ProfilesList.ItemsSource = null;
        ProfilesList.ItemsSource = _profileStore.GetProfiles();
        ScheduleProfile.ItemsSource = null;
        ScheduleProfile.ItemsSource = _profileStore.GetProfiles();
        _loading = false;
    }

    private void LoadSchedules()
    {
        _loading = true;
        SchedulesGrid.ItemsSource = null;
        SchedulesGrid.ItemsSource = _scheduleStore.GetSchedules();
        _loading = false;
    }

    private AutomationProfile ReadProfile()
    {
        if (string.IsNullOrWhiteSpace(ProfileName.Text)) throw new ArgumentException("Profile name is required.");
        if (string.IsNullOrWhiteSpace(InputFolder.Text)) throw new ArgumentException("Input folder is required.");
        if (string.IsNullOrWhiteSpace(OutputFolder.Text)) throw new ArgumentException("Output folder is required.");
        var selected = ProfilesList.SelectedItem as AutomationProfile;
        return new AutomationProfile
        {
            Id = selected?.Id ?? Guid.NewGuid().ToString("N"),
            Name = ProfileName.Text.Trim(),
            InputFolder = InputFolder.Text.Trim().Trim('"'),
            OutputFolder = OutputFolder.Text.Trim().Trim('"'),
            IncludeSubfolders = IncludeSubfolders.IsChecked == true,
            IncludePattern = string.IsNullOrWhiteSpace(IncludePattern.Text) ? "*" : IncludePattern.Text.Trim(),
            ExcludePattern = ExcludePattern.Text.Trim(),
            Format = (Format.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "DXF",
            TargetLengthUnit = (TargetLengthUnit.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Document units",
            FileNameTemplate = FileTemplate.Text,
            DeliveryMode = (DeliveryMode.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "NONE",
            PackageName = PackageName.Text,
            PrioritySupport = PrioritySupport.IsChecked == true
        };
    }

    private void WriteProfile(AutomationProfile profile)
    {
        ProfileName.Text = profile.Name;
        InputFolder.Text = profile.InputFolder;
        OutputFolder.Text = profile.OutputFolder;
        IncludeSubfolders.IsChecked = profile.IncludeSubfolders;
        IncludePattern.Text = profile.IncludePattern;
        ExcludePattern.Text = profile.ExcludePattern;
        Format.SelectedItem = Format.Items.Cast<ComboBoxItem>().FirstOrDefault(item =>
            string.Equals(item.Content?.ToString(), profile.Format, StringComparison.OrdinalIgnoreCase)) ?? Format.Items[0];
        TargetLengthUnit.SelectedItem = TargetLengthUnit.Items.Cast<ComboBoxItem>().FirstOrDefault(item =>
            string.Equals(item.Content?.ToString(), profile.TargetLengthUnit, StringComparison.OrdinalIgnoreCase)) ?? TargetLengthUnit.Items[0];
        FileTemplate.Text = profile.FileNameTemplate;
        DeliveryMode.SelectedItem = DeliveryMode.Items.Cast<ComboBoxItem>().FirstOrDefault(item =>
            string.Equals(item.Content?.ToString(), profile.DeliveryMode, StringComparison.OrdinalIgnoreCase)) ?? DeliveryMode.Items[0];
        PackageName.Text = profile.PackageName;
        PrioritySupport.IsChecked = profile.PrioritySupport;
    }

    private void ProfilesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || ProfilesList.SelectedItem is not AutomationProfile profile) return;
        WriteProfile(profile);
    }

    private void SaveProfile_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var profile = _profileStore.Save(ReadProfile());
            LoadProfiles();
            ProfilesList.SelectedItem = _profileStore.GetProfiles().FirstOrDefault(item => item.Id == profile.Id);
            StatusText.Text = "Profile saved: " + profile.Name;
        }
        catch (Exception ex)
        {
            StatusText.Text = "Profile save failed: " + ex.Message;
        }
    }

    private void DeleteProfile_Click(object sender, RoutedEventArgs e)
    {
        if (ProfilesList.SelectedItem is not AutomationProfile profile) return;
        _profileStore.Delete(profile.Id);
        LoadProfiles();
        StatusText.Text = "Profile deleted: " + profile.Name;
    }

    private void RunProfile_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var profile = ReadProfile();
            var matches = AutomationRuleEngine.EvaluateFolder(profile, RuntimeDefaults.AutomationMaxSubmissionJobs);
            if (matches.Count > RuntimeDefaults.AutomationMaxSubmissionJobs)
                throw new InvalidOperationException($"Automation profile run is limited to {RuntimeDefaults.AutomationMaxSubmissionJobs} jobs. Narrow the input folder or submit fewer files.");
            var added = 0;
            foreach (var match in matches)
            {
                if (_viewModel.EnqueueAutomationJob(AutomationJobFactory.Create(profile, match.SourcePath)))
                    added++;
            }
            if (profile.PrioritySupport)
            {
                var request = _viewModel.CreatePrioritySupportRequest(
                    "Automation profile run: " + profile.Name,
                    $"Profile '{profile.Name}' queued {added} job(s) from {profile.InputFolder}.",
                    profile.OutputFolder);
                StatusText.Text = $"Profile queued {added} job(s). Local support handoff: {request.TextPath}";
            }
            else
            {
                StatusText.Text = $"Profile queued {added} job(s) from {matches.Count} matched file(s).";
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = "Profile run failed: " + ex.Message;
        }
    }

    private void SaveSchedule_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (ScheduleProfile.SelectedItem is not AutomationProfile profile) throw new ArgumentException("Select an automation profile.");
            if (string.IsNullOrWhiteSpace(ScheduleName.Text)) throw new ArgumentException("Schedule name is required.");
            if (ScheduleDate.SelectedDate is not DateTime date) throw new ArgumentException("Schedule date is required.");
            if (!TimeSpan.TryParse(ScheduleTime.Text, out var time)) throw new ArgumentException("Schedule time must use HH:mm.");
            var local = new DateTimeOffset(date.Date + time, TimeZoneInfo.Local.GetUtcOffset(date.Date + time));
            var schedule = new ScheduledExportDefinition
            {
                Name = ScheduleName.Text.Trim(),
                ProfileId = profile.Id,
                RunAtUtc = local.ToUniversalTime(),
                Recurrence = (ScheduleRecurrence.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "ONCE",
                Enabled = true
            };
            _scheduleStore.Save(schedule);
            LoadSchedules();
            StatusText.Text = "Schedule saved: " + schedule.Name;
        }
        catch (Exception ex)
        {
            StatusText.Text = "Schedule save failed: " + ex.Message;
        }
    }

    private void RunDue_Click(object sender, RoutedEventArgs e)
    {
        var count = _viewModel.RunDueSchedulesNow();
        LoadSchedules();
        StatusText.Text = $"Due schedules processed: {count}.";
    }

    private void DeleteSchedule_Click(object sender, RoutedEventArgs e)
    {
        if (SchedulesGrid.SelectedItem is not ScheduledExportDefinition schedule) return;
        _scheduleStore.Delete(schedule.Id);
        LoadSchedules();
        StatusText.Text = "Schedule deleted: " + schedule.Name;
    }

    private void PackageOutputs_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var outputFolder = string.IsNullOrWhiteSpace(OutputFolder.Text) ? _viewModel.CurrentOutputFolder : OutputFolder.Text;
            var path = _viewModel.PackageAutomationOutputs(outputFolder, PackageName.Text);
            StatusText.Text = "Delivery package created: " + path;
        }
        catch (Exception ex)
        {
            StatusText.Text = "Delivery packaging failed: " + ex.Message;
        }
    }

    private void CreateSupport_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var outputFolder = string.IsNullOrWhiteSpace(OutputFolder.Text) ? _viewModel.CurrentOutputFolder : OutputFolder.Text;
            var request = _viewModel.CreatePrioritySupportRequest(SupportSubject.Text, SupportDescription.Text, outputFolder);
            StatusText.Text = "Local support request created: " + request.TextPath;
        }
        catch (Exception ex)
        {
            StatusText.Text = "Local support request failed: " + ex.Message;
        }
    }
}
