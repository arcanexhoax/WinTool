using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace WinTool.WinUI.UI;

public partial class PopupBackdrop : DesktopAcrylicBackdrop
{
    protected override void OnTargetConnected(ICompositionSupportsSystemBackdrop connectedTarget, XamlRoot xamlRoot)
    {
        base.OnTargetConnected(connectedTarget, xamlRoot);
        GetDefaultSystemBackdropConfiguration(connectedTarget, xamlRoot).IsInputActive = true;
    }

    protected override void OnDefaultSystemBackdropConfigurationChanged(ICompositionSupportsSystemBackdrop target, XamlRoot xamlRoot)
    {
        // TODO remove when https://github.com/microsoft/WindowsAppSDK/discussions/4103 is fixed
        if (target is null)
            return;

        base.OnDefaultSystemBackdropConfigurationChanged(target, xamlRoot);
        GetDefaultSystemBackdropConfiguration(target, xamlRoot).IsInputActive = true;
    }
}
