using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using WinTool.WinUI.ViewModels.Settings;

namespace WinTool.WinUI.Views.Settings;

public partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel { get; private set; } = null!;

    public SettingsPage()
    {
        InitializeComponent();
    }

    public void OpenAbout()
    {
        AboutExpander.IsExpanded = true;
        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () =>
        {
            ContentScrollViewer.UpdateLayout();
            ContentScrollViewer.ChangeView(null, ContentScrollViewer.ScrollableHeight, null);
        });
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        DataContext = ViewModel = (SettingsViewModel)e.Parameter;
        Bindings.Update();
    }
}
