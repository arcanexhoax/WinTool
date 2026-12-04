using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using WinTool.WinUI.ViewModels.Shortcuts;

namespace WinTool.WinUI.Views.Shortcuts;

public partial class ShortcutsPage : Page
{
    public ShortcutsViewModel ViewModel { get; private set; } = null!;

    public ShortcutsPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        DataContext = ViewModel = (ShortcutsViewModel)e.Parameter;
        Bindings.Update();
    }
}
