using System;
using System.Runtime.InteropServices;

namespace WinTool.WinUI.Native.Shell;

[ComImport]
[Guid("EA1AFB91-9E28-4B86-90E9-9E9F8A5EEFAF")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ITaskbarList3
{
    void HrInit();
    void AddTab(nint hwnd);
    void DeleteTab(nint hwnd);
    void ActivateTab(nint hwnd);
    void SetActiveAlt(nint hwnd);
    void MarkFullscreenWindow(nint hwnd, [MarshalAs(UnmanagedType.Bool)] bool fullscreen);
    void SetProgressValue(nint hwnd, ulong completed, ulong total);
    void SetProgressState(nint hwnd, uint flags);
    void RegisterTab(nint tab, nint mdi);
    void UnregisterTab(nint tab);
    void SetTabOrder(nint tab, nint insertBefore);
    void SetTabActive(nint tab, nint mdi, uint reserved);
    void ThumbBarAddButtons(nint hwnd, uint count, nint buttons);
    void ThumbBarUpdateButtons(nint hwnd, uint count, nint buttons);
    void ThumbBarSetImageList(nint hwnd, nint imageList);
    void SetOverlayIcon(nint hwnd, nint icon, [MarshalAs(UnmanagedType.LPWStr)] string? description);
    void SetThumbnailTooltip(nint hwnd, [MarshalAs(UnmanagedType.LPWStr)] string tooltip);
    void SetThumbnailClip(nint hwnd, nint clip);
}
