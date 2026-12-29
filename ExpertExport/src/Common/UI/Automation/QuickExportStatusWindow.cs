using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using InventorExport.Core.Automation;
using InventorExport.Engines;
using InventorExport.UI.Localization;

namespace InventorExport.UI.Automation;

/// <summary>Small non-modal status window for one or more Quick Export automation jobs.</summary>
public sealed class QuickExportStatusWindow : Window
{
    private readonly AutomationJobStore _store;
    private readonly IReadOnlyList<string> _jobIds;
    private readonly DispatcherTimer _timer;
    private readonly TextBlock _detailText;
    private readonly TextBlock _statusText;
    private readonly ProgressBar _progress;
    private readonly Button _actionButton;
    private bool _terminal;
    private bool _verifyStarted;

    public QuickExportStatusWindow(AutomationJobStore store, string jobId)
        : this(store, new[] { ValidateJobId(jobId) })
    {
    }

    public QuickExportStatusWindow(AutomationJobStore store, IReadOnlyList<string> jobIds)
    {
        if (store is null)
            throw new ArgumentNullException(nameof(store));
        if (jobIds is null)
            throw new ArgumentNullException(nameof(jobIds));

        _jobIds = jobIds.Where(id => !string.IsNullOrWhiteSpace(id)).ToArray();
        if (_jobIds.Count == 0)
            throw new ArgumentException("At least one job id is required.", nameof(jobIds));

        _store = store;
        Title = LocalizationService.Translate("Expert Export - Quick Export");
        AutomationProperties.SetAutomationId(this, "ExpertExport_QuickExportStatusWindow");
        AutomationProperties.SetName(this, LocalizationService.Translate("Quick Export status"));
        Width = 560;
        Height = 250;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        InventorThemeService.Apply(this);

        var root = new Grid { Margin = new Thickness(18) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var title = new TextBlock
        {
            Text = LocalizationService.Translate("Quick Export"),
            FontSize = 18,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 10)
        };
        AutomationProperties.SetAutomationId(title, "ExpertExport_QuickExportTitle");
        AutomationProperties.SetName(title, LocalizationService.Translate("Quick Export"));
        Grid.SetRow(title, 0);
        root.Children.Add(title);

        _detailText = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 10)
        };
        AutomationProperties.SetAutomationId(_detailText, "ExpertExport_QuickExportDetailText");
        AutomationProperties.SetName(_detailText, LocalizationService.Translate("Quick Export job details"));
        _detailText.SetResourceReference(TextBlock.ForegroundProperty, "EE.MutedForeground");
        Grid.SetRow(_detailText, 1);
        root.Children.Add(_detailText);

        _progress = new ProgressBar
        {
            Height = 18,
            IsIndeterminate = true,
            Margin = new Thickness(0, 0, 0, 10)
        };
        AutomationProperties.SetAutomationId(_progress, "ExpertExport_QuickExportProgress");
        AutomationProperties.SetName(_progress, LocalizationService.Translate("Quick Export progress"));
        _progress.SetResourceReference(ProgressBar.ForegroundProperty, "EE.Accent");
        Grid.SetRow(_progress, 2);
        root.Children.Add(_progress);

        _statusText = new TextBlock
        {
            Text = LocalizationService.Translate("Queued..."),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 10)
        };
        AutomationProperties.SetAutomationId(_statusText, "ExpertExport_QuickExportStatusText");
        BindingOperations.SetBinding(
            _statusText,
            AutomationProperties.NameProperty,
            new Binding(nameof(TextBlock.Text))
            {
                Source = _statusText,
                StringFormat = LocalizationService.Translate("Quick Export status") + ": {0}"
            });
        AutomationProperties.SetLiveSetting(_statusText, AutomationLiveSetting.Polite);
        _statusText.SetResourceReference(TextBlock.ForegroundProperty, "EE.Foreground");
        Grid.SetRow(_statusText, 3);
        root.Children.Add(_statusText);

        _actionButton = new Button
        {
            Content = LocalizationService.Translate("Cancel"),
            HorizontalAlignment = HorizontalAlignment.Right,
            Width = 100,
            Padding = new Thickness(8, 4, 8, 4),
            IsDefault = true
        };
        AutomationProperties.SetAutomationId(_actionButton, "ExpertExport_QuickExportActionBtn");
        AutomationProperties.SetName(_actionButton, LocalizationService.Translate("Cancel Quick Export"));
        _actionButton.SetResourceReference(Button.BackgroundProperty, "EE.SecondaryBackground");
        _actionButton.SetResourceReference(Button.ForegroundProperty, "EE.Foreground");
        _actionButton.SetResourceReference(Button.BorderBrushProperty, "EE.Border");
        _actionButton.Click += OnActionClicked;
        Grid.SetRow(_actionButton, 4);
        root.Children.Add(_actionButton);

        Content = root;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(RuntimeLimits.QuickExportStatusRefreshMilliseconds) };
        _timer.Tick += (_, _) => Refresh();
        _timer.Start();
        Closed += (_, _) => _timer.Stop();
        Refresh();
    }

    private static string ValidateJobId(string jobId)
    {
        if (string.IsNullOrWhiteSpace(jobId))
            throw new ArgumentException("A job id is required.", nameof(jobId));
        return jobId;
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            if (_terminal)
                Close();
            else
                OnActionClicked(this, new RoutedEventArgs());
            e.Handled = true;
            return;
        }
        base.OnPreviewKeyDown(e);
    }

    private void SetTerminalAction()
    {
        _actionButton.Content = LocalizationService.Translate("Close");
        AutomationProperties.SetName(_actionButton, LocalizationService.Translate("Close Quick Export status"));
        _actionButton.IsEnabled = true;
    }

    private void OnActionClicked(object sender, RoutedEventArgs e)
    {
        if (_terminal)
        {
            Close();
            return;
        }

        _actionButton.IsEnabled = false;
        _statusText.Text = LocalizationService.Translate("Cancel requested. Waiting for the current Inventor operation to finish...");
        foreach (var jobId in _jobIds)
        {
            try { _store.RequestCancel(jobId); }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
            {
                _statusText.Text = LocalizationService.Format("Cancel request failed: {0}", ex.Message);
            }
        }
    }

    private void Refresh()
    {
        try
        {
            var jobs = _jobIds.Select(id => _store.Get(id)).ToArray();
            if (jobs.Any(job => job is null))
            {
                _timer.Stop();
                _terminal = true;
                _progress.IsIndeterminate = false;
                _statusText.Text = LocalizationService.Translate("Job was not found.");
                SetTerminalAction();
                return;
            }

            var existingJobs = jobs.Select(job => job!).ToArray();
            var first = existingJobs[0];
            _detailText.Text =
                LocalizationService.Translate("Source: ") + first.SourcePath + Environment.NewLine +
                LocalizationService.Translate("Format: ") + first.Format + LocalizationService.Translate(" | Output: ") + first.OutputFolder + Environment.NewLine +
                LocalizationService.Translate("Template: ") + first.FileNameTemplate + LocalizationService.Translate(" | Collision: ") + first.CollisionMode;

            var succeeded = existingJobs.Count(job => job.Status == AutomationJobStatuses.Succeeded);
            var failed = existingJobs.Count(job => job.Status == AutomationJobStatuses.Failed);
            var cancelled = existingJobs.Count(job => job.Status == AutomationJobStatuses.Cancelled);
            var completed = succeeded + failed + cancelled;
            _progress.IsIndeterminate = false;
            _progress.Maximum = existingJobs.Length;
            _progress.Value = completed;

            if (existingJobs.Length == 1 && completed == 0)
            {
                _statusText.Text = LocalizationService.Format("{0} (attempt {1})", first.Status, first.Attempts);
                return;
            }

            if (completed == existingJobs.Length)
            {
                _terminal = true;
                _timer.Stop();
                SetTerminalAction();

                if (existingJobs.Length == 1 && failed == 1)
                {
                    _statusText.Text = "Failed: " + first.LastError;
                    return;
                }
                if (existingJobs.Length == 1 && cancelled == 1)
                {
                    _statusText.Text = "Cancelled: " + first.LastError;
                    return;
                }
                if (failed > 0 || cancelled > 0)
                {
                    _statusText.Text = $"{succeeded} succeeded | {failed} failed | {cancelled} cancelled";
                    var firstFailure = existingJobs.FirstOrDefault(job =>
                        job.Status == AutomationJobStatuses.Failed && !string.IsNullOrWhiteSpace(job.LastError));
                    if (firstFailure is not null)
                        _statusText.Text += Environment.NewLine + firstFailure.LastError;
                    return;
                }
                if (_verifyStarted)
                    return;
                _verifyStarted = true;
                _statusText.Text = LocalizationService.Translate("Export succeeded. Verifying output...");
                _ = VerifyAsync(existingJobs);
                return;
            }

            _statusText.Text = $"{completed}/{existingJobs.Length} complete | {succeeded} succeeded | {failed} failed | {cancelled} cancelled";
        }
        catch (Exception ex)
        {
            _statusText.Text = LocalizationService.Format("Status refresh failed: {0}", ex.Message);
        }
    }

    private async Task VerifyAsync(IReadOnlyList<AutomationJob> jobs)
    {
        var verified = 0;
        var failures = new List<string>();
        foreach (var job in jobs)
        {
            try
            {
                var format = ExportFormatExtensions.FromExtension(job.LastOutputPath) ??
                    ExportFormatExtensions.Parse(job.Format);
                var result = await new ExportFileVerifier().VerifyAsync(job.LastOutputPath, format, default);
                if (result.Success)
                    verified++;
                else
                    failures.Add(job.LastOutputPath + ": " + result.ErrorMessage);
            }
            catch (Exception ex)
            {
                failures.Add(job.LastOutputPath + ": " + ex.Message);
            }
        }

        if (failures.Count == 0)
        {
            _statusText.Text = LocalizationService.Format("Succeeded and verified: {0}", verified);
            _statusText.SetResourceReference(TextBlock.ForegroundProperty, "EE.Success");
        }
        else
        {
            _statusText.Text = LocalizationService.Format("Succeeded and verified: {0}/{1}", verified, jobs.Count) +
                Environment.NewLine + string.Join(Environment.NewLine, failures.Take(3));
            _statusText.SetResourceReference(TextBlock.ForegroundProperty, "EE.Error");
        }
    }
}
