using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinTool.Models;
using WinTool.ViewModels.Settings;

namespace WinTool.Views.Settings;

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
