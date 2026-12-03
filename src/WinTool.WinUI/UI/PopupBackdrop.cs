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
        // Sometimes target may be null when the window is closing
        if (target is null)
            return;

        base.OnDefaultSystemBackdropConfigurationChanged(target, xamlRoot);
        GetDefaultSystemBackdropConfiguration(target, xamlRoot).IsInputActive = true;
    }
}
