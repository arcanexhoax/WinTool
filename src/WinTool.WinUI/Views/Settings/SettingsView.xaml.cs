using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using WinTool.WinUI.ViewModels.Settings;

namespace WinTool.WinUI.Views.Settings;

// TODO rename to SettingsPage
public partial class SettingsView : Page
{
    public SettingsViewModel ViewModel { get; private set; } = null!;

    public SettingsView()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        DataContext = ViewModel = (SettingsViewModel)e.Parameter;
        Bindings.Update();
    }
}
