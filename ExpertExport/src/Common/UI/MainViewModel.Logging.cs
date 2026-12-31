using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Telemetry;
using InventorExport.Engines.Diagnostics;

namespace InventorExport.UI;

public sealed class LocalLogLevelOption
{
    public LocalLogLevelOption(LocalLogLevel level, string displayName, string description)
    {
        Level = level;
        DisplayName = displayName;
        Description = description;
    }

    public LocalLogLevel Level { get; }
    public string DisplayName { get; }
    public string Description { get; }
}

public sealed partial class MainViewModel
{
    public IReadOnlyList<LocalLogLevelOption> LogLevelOptions { get; } = new[]
    {
        new LocalLogLevelOption(LocalLogLevel.Debug, "DEBUG", "Detailed diagnostic messages."),
        new LocalLogLevelOption(LocalLogLevel.Info, "INFO", "Normal lifecycle and export messages."),
        new LocalLogLevelOption(LocalLogLevel.Warn, "WARN", "Warnings and recoverable problems."),
        new LocalLogLevelOption(LocalLogLevel.Error, "ERROR", "Errors and failed operations."),
        new LocalLogLevelOption(LocalLogLevel.Fatal, "FATAL", "Fatal process errors only.")
    };

    public RelayCommand OpenLogFolderCommand { get; }

    public bool LoggingEnabled
    {
        get => _loggingEnabled;
        set
        {
            if (!SetProperty(ref _loggingEnabled, value))
                return;
            RecordTelemetryOption(TelemetryOption.LoggingEnabled, value.ToString());
            LocalLog.Configure(value, SelectedLogLevel.Level);
            _settings.SetValue("User", "EnableLogging", value);
            try
            {
                _settings.Save();
                LoggingStatus = value
                    ? "Local logging is on. Minimum level: " + SelectedLogLevel.DisplayName + ". Daily files are kept for 7 days."
                    : "Local logging is off. No log files are written.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                LoggingStatus = "Local logging changed, but the setting could not be saved: " + ex.Message;
            }
            RefreshLoggingStatus();
        }
    }

    public LocalLogLevelOption SelectedLogLevel
    {
        get => _selectedLogLevel ?? LogLevelOptions.First(option => option.Level == LocalLogLevel.Info);
        set
        {
            if (value is null)
                return;
            if (!SetProperty(ref _selectedLogLevel, value))
                return;
            RecordTelemetryOption(TelemetryOption.LogLevel, value.Level.ToString());
            LocalLog.Configure(LoggingEnabled, value.Level);
            _settings.SetValue("User", "LogLevel", value.Level.ToString());
            try
            {
                _settings.Save();
                LoggingStatus = LoggingEnabled
                    ? "Local logging is on. Minimum level: " + value.DisplayName + "."
                    : "Local logging is off. No log files are written.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                LoggingStatus = "Log level changed, but the setting could not be saved: " + ex.Message;
            }
            RefreshLoggingStatus();
        }
    }

    public string LogDirectoryPath => ApplicationPaths.LogDirectoryPath;

    public string CurrentLogPath => LocalLog.CurrentLogPath;

    public string SelectedLogLevelDescription => SelectedLogLevel.Description;

    public string LoggingStatus
    {
        get => _loggingStatus;
        private set => SetProperty(ref _loggingStatus, value);
    }

    private void OpenLogFolder()
    {
        try
        {
            Directory.CreateDirectory(LogDirectoryPath);
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = "\"" + LogDirectoryPath + "\"",
                UseShellExecute = true
            });
            LoggingStatus = "Log folder opened.";
        }
        catch (Exception ex)
        {
            LoggingStatus = "Log folder could not be opened: " + ex.Message;
        }
    }

    private void RefreshLoggingStatus()
    {
        if (string.IsNullOrWhiteSpace(_loggingStatus) ||
            _loggingStatus.StartsWith("Local logging is off", StringComparison.Ordinal) ||
            _loggingStatus.StartsWith("Local logging is on", StringComparison.Ordinal))
        {
            _loggingStatus = LoggingEnabled
                ? "Local logging is on. Minimum level: " + SelectedLogLevel.DisplayName + "."
                : "Local logging is off. No log files are written.";
        }
        OnPropertyChanged(nameof(LoggingStatus));
        OnPropertyChanged(nameof(SelectedLogLevelDescription));
        OnPropertyChanged(nameof(CurrentLogPath));
    }
}
