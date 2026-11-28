using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace WinTool.WinUI.UI;

public class PopupBackdrop : DesktopAcrylicBackdrop
{
    protected override void OnTargetConnected(ICompositionSupportsSystemBackdrop connectedTarget, XamlRoot xamlRoot)
    {
        base.OnTargetConnected(connectedTarget, xamlRoot);
        GetDefaultSystemBackdropConfiguration(connectedTarget, xamlRoot).IsInputActive = true;
    }

    protected override void OnDefaultSystemBackdropConfigurationChanged(ICompositionSupportsSystemBackdrop target, XamlRoot xamlRoot)
    {
        base.OnDefaultSystemBackdropConfigurationChanged(target, xamlRoot);
        GetDefaultSystemBackdropConfiguration(target, xamlRoot).IsInputActive = true;
    }
}
