using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.IO;
using Windows.Graphics;
using WinTool.WinUI.ViewModels;
using WinTool.WinUI.ViewModels.Features;
using WinTool.WinUI.ViewModels.Settings;
using WinTool.WinUI.ViewModels.Shortcuts;
using WinTool.WinUI.Views.Features;
using WinTool.WinUI.Views.Settings;
using WinTool.WinUI.Views.Shortcuts;

namespace WinTool.WinUI.Views;

public partial class MainWindow : Window
{
    private readonly ShortcutsViewModel _shortcutsViewModel;
    private readonly FeaturesViewModel _featuresViewModel;
    private readonly SettingsViewModel _settingsViewModel;

    private bool _allowClose;

    public MainViewModel ViewModel { get; }

    public MainWindow(MainViewModel mainViewModel, ShortcutsViewModel shortcutsViewModel, FeaturesViewModel featuresViewModel, SettingsViewModel settingsViewModel)
    {
        _shortcutsViewModel = shortcutsViewModel;
        _featuresViewModel = featuresViewModel;
        _settingsViewModel = settingsViewModel;

        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
        AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;

        ((FrameworkElement)Content).DataContext = ViewModel = mainViewModel;

        AppWindow.Resize(new SizeInt32(1000, 600));
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Resources", "icon.ico"));

        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.PreferredMinimumWidth = 900;
            presenter.PreferredMinimumHeight = 400;
        }

        Tabs.SelectedItem = ShortcutsTab;

        AppWindow.Closing += OnClosing;
        Closed += OnClosed;
    }

    public void ForceClose()
    {
        _allowClose = true;
        Close();
    }

    public void OpenAboutSettings()
    {
        Tabs.SelectedItem = SettingsTab;

        //if (TabContent.Content is SettingsView settingsView)
        //    settingsView.OpenAbout();
    }

    public void SetUpdateOverlay(bool isUpdateAvailable)
    {
        //TaskbarInfo.Overlay = isUpdateAvailable
        //    ? new BitmapImage(new Uri("pack://application:,,,/Resources/update-overlay.png"))
        //    : null;
    }

    private void OnTabSelected(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item)
            return;

        var (pageType, vm) = item.Name switch
        {
            "ShortcutsTab" => (typeof(ShortcutsView), _shortcutsViewModel),
            "FeaturesTab" => (typeof(FeaturesView), _featuresViewModel),
            "SettingsTab" => (typeof(SettingsView), _settingsViewModel),
            _ => (typeof(Page), (ObservableObject?)null)
        };

        if (TabContent.CurrentSourcePageType == pageType)
            return;

        TabContent.Navigate(pageType, vm);
    }

    private void OnClosing(AppWindow sender, AppWindowClosingEventArgs e)
    {
        if (_allowClose)
            return;

        e.Cancel = true;

        AppWindow.Hide();
        ViewModel.OnWindowHidden();
    }

    private void OnClosed(object _, WindowEventArgs e) => _settingsViewModel.Dispose();
}
