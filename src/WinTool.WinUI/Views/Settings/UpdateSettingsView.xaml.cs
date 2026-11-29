using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinTool.WinUI.Models;
using WinTool.WinUI.ViewModels.Settings;

namespace WinTool.WinUI.Views.Settings;

public partial class UpdateSettingsView : UserControl
{
    public UpdateSettingsViewModel ViewModel
    {
        get; set
        {
            field = value;
            Bindings.Update();
        }
    } = null!;

    public UpdateSettingsView()
    {
        InitializeComponent();
    }

    private Visibility GetVisibility(UpdateState currentState, UpdateState expectedState) => currentState == expectedState 
        ? Visibility.Visible 
        : Visibility.Collapsed;

    private Visibility GetCheckVisibility(UpdateState state) => state is UpdateState.NotChecked or UpdateState.UpToDate 
        ? Visibility.Visible 
        : Visibility.Collapsed;
}
