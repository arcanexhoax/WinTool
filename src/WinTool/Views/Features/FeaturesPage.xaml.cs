using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using WinTool.ViewModels.Features;

namespace WinTool.Views.Features;

public partial class FeaturesPage : Page
{
    public FeaturesPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        DataContext = (FeaturesViewModel)e.Parameter;
    }
}
