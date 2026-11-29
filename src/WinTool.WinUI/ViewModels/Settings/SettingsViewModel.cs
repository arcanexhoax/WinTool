using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using System;
using WinTool.WinUI.CommandLine;
using WinTool.WinUI.Options;
using WinTool.WinUI.Properties;
using WinTool.WinUI.Services;

namespace WinTool.WinUI.ViewModels.Settings;

public partial class SettingsViewModel : ObservableObject, IDisposable
{
    private const string GitHubUri = "https://github.com/arcanexhoax/WinTool";
    private const string RegKeyName = "WinTool";

    private readonly ILogger _logger;
    private readonly ProcessHelper _processHelper;
    private readonly WritableOptions<SettingsOptions> _settingsOptions;
    private readonly DialogService _dialogService;
    private readonly bool _isInitializing;

    public bool LaunchOnWindowsStartup
    {
        get; set
        {
            try
            {
                if (SetProperty(ref field, value) && !_isInitializing)
                {
                    _settingsOptions.Update(o => o.WindowsStartupEnabled = value);
                }

                using RegistryKey runKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true) ??
                    throw new InvalidOperationException("Unable to open registry.");

                if (value)
                {
                    runKey.SetValue(RegKeyName, $@"""{Environment.ProcessPath!}"" {BackgroundParameter.ParameterName}");
                }
                else
                {
                    if (runKey.GetValue(RegKeyName) is not null)
                        runKey.DeleteValue(RegKeyName);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting Windows startup");
                _ = _dialogService.ShowErrorAsync(string.Format(Resources.SetWindowsStartupError, ex.Message));
            }
        }
    }

    public bool AlwaysRunAsAdmin
    {
        get; set
        {
            if (SetProperty(ref field, value) && !_isInitializing)
            {
                _settingsOptions.Update(o => o.AlwaysRunAsAdmin = value);
            }
        }
    }

    public AppTheme SelectedAppTheme
    {
        get; set
        {
            if (SetProperty(ref field, value) && !_isInitializing)
            {
                _settingsOptions.Update(o => o.AppTheme = value);
            }
        }
    }

    public AnimationMode SelectedAnimationMode
    {
        get; set
        {
            if (SetProperty(ref field, value) && !_isInitializing)
            {
                _settingsOptions.Update(o => o.AnimationMode = value);
            }
        }
    }

    public string? SelectedLanguage
    {
        get; set
        {
            if (SetProperty(ref field, value) && !_isInitializing)
            {
                _settingsOptions.Update(o => o.Language = value);
            }
        }
    }

    public bool NewVersionNotifications
    {
        get; set
        {
            if (SetProperty(ref field, value) && !_isInitializing)
            {
                _settingsOptions.Update(o => o.Notifications.NewVersions = value);
            }
        }
    }

    public UpdateSettingsViewModel UpdateViewModel { get; }

    public SettingsViewModel(ILogger<SettingsViewModel> logger, ProcessHelper processHelper, WritableOptions<SettingsOptions> settingsOptions, UpdateSettingsViewModel updateViewModel, DialogService dialogService)
    {
        _logger = logger;
        _processHelper = processHelper;
        _settingsOptions = settingsOptions;
        _dialogService = dialogService;
        _isInitializing = true;

        UpdateViewModel = updateViewModel;
        LaunchOnWindowsStartup = _settingsOptions.CurrentValue.WindowsStartupEnabled;
        AlwaysRunAsAdmin = _settingsOptions.CurrentValue.AlwaysRunAsAdmin;
        SelectedAppTheme = _settingsOptions.CurrentValue.AppTheme;
        SelectedAnimationMode = _settingsOptions.CurrentValue.AnimationMode;
        SelectedLanguage = _settingsOptions.CurrentValue.Language;
        NewVersionNotifications = _settingsOptions.CurrentValue.Notifications.NewVersions;

        _isInitializing = false;
    }

    [RelayCommand]
    private void OpenGitHub()
    {
        _processHelper.Start(GitHubUri, null, false);
    }

    public void Dispose()
    {
        UpdateViewModel.Dispose();
    }
}
