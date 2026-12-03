using System;
using System.Runtime.InteropServices;
using System.Text;

namespace WinTool.WinUI.Native;

public class NativeMethods
{
    private const int SW_NORMAL = 1;
    private const uint WM_SYSCOMMAND = 0x0112;
    private const uint WM_LBUTTONUP = 0x0202;
    private const int SC_MOUSEMOVE = 0xF012;
    public const int CHILDID_SELF = 0;
    public const uint OBJID_CARET = 0xFFFFFFF8;
    public const int GA_ROOTOWNER = 3;

    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const int SHCNE_CREATE = 0x00000002;
    private const uint SHCNF_PATHW = 0x0005;
    private const uint SHCNF_FLUSH = 0x1000;

    private static readonly IntPtr HWND_TOPMOST = new(-1);

    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
    public delegate void EffectivePowerModeCallback(EffectivePowerMode mode, nint context);
    public delegate nint SubclassProc(nint hwnd, uint message, nuint wParam, nint lParam, nuint subclassId, nuint referenceData);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern uint RegisterWindowMessage(string message);

    [DllImport("user32.dll", SetLastError = true)]
    internal static extern bool ChangeWindowMessageFilterEx(nint hwnd, uint message, uint action, nint changeFilter);

    [DllImport("comctl32.dll")]
    internal static extern bool SetWindowSubclass(nint hwnd, SubclassProc callback, nuint subclassId, nuint referenceData);

    [DllImport("comctl32.dll")]
    internal static extern bool RemoveWindowSubclass(nint hwnd, SubclassProc callback, nuint subclassId);

    [DllImport("comctl32.dll")]
    internal static extern nint DefSubclassProc(nint hwnd, uint message, nuint wParam, nint lParam);

    [DllImport("user32.dll")]
    internal static extern bool DestroyIcon(nint icon);

    [DllImport("user32.dll")]
    internal static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    internal static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string? windowTitle);

    [DllImport("user32.dll")]
    internal static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    internal static extern int GetSystemMetrics(int nIndex);

    [DllImport("user32.dll")]
    internal static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    internal static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern nint SendMessage(nint hWnd, uint msg, nint wParam, nint lParam);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    internal static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll")]
    private static extern bool GetGUIThreadInfo(uint idThread, ref GUITHREADINFO lpgui);

    [DllImport("oleacc.dll")]
    internal static extern int AccessibleObjectFromWindow(nint hwnd, uint id, ref Guid iid, [In, Out, MarshalAs(UnmanagedType.IUnknown)] ref object? ppvObject);

    [DllImport("user32.dll", SetLastError = true)]
    internal static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
    private static extern int SHLoadIndirectString(string source, StringBuilder output, uint outputLength, nint reserved);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern void SHChangeNotify(int wEventId, uint uFlags, string dwItem1, nint dwItem2);

    [DllImport("user32.dll")]
    internal static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindowLong(IntPtr hWnd, GWL nIndex);

    [DllImport("user32.dll")]
    private static extern IntPtr SetWindowLong(IntPtr hWnd, GWL nIndex, IntPtr dwNewLong);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll", SetLastError = true)]
    internal static extern IntPtr GetKeyboardLayout(uint idThread);

    [DllImport("user32.dll")]
    internal static extern int GetKeyboardLayoutList(int nBuff, [Out] IntPtr[]? lpList);

    [DllImport("user32.dll")]
    internal static extern uint GetDpiForWindow(nint hwnd);

    [DllImport("user32.dll")]
    public static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

    [DllImport("powrprof.dll")]
    public static extern uint PowerRegisterForEffectivePowerModeNotifications(uint version, EffectivePowerModeCallback callback, nint context, out nint handle);

    public static string? GetClassName(nint hWnd)
    {
        var className = new StringBuilder(256);
        return GetClassName(hWnd, className, className.Capacity) > 0 ? className.ToString() : null;
    }

    public static string? LoadIndirectString(string source)
    {
        var output = new StringBuilder(256);
        int result = SHLoadIndirectString(source, output, (uint)output.Capacity, nint.Zero);

        return result >= 0 && output.Length > 0 ? output.ToString() : null;
    }

    public static void NotifyShellFileCreated(string path)
    {
        SHChangeNotify(SHCNE_CREATE, SHCNF_PATHW | SHCNF_FLUSH, path, nint.Zero);
    }

    public static bool ShowWindow(string windowTitle)
    {
        var hwnd = FindWindow(null, windowTitle);

        if (hwnd == nint.Zero)
            return false;

        ShowWindow(hwnd, SW_NORMAL);
        SetForegroundWindow(hwnd);

        return true;
    }

    public static void DragMove(nint hwnd)
    {
        ReleaseCapture();
        SendMessage(hwnd, WM_SYSCOMMAND, SC_MOUSEMOVE, nint.Zero);
        SendMessage(hwnd, WM_LBUTTONUP, nint.Zero, nint.Zero);
    }

    public static void ConfigurePopup(nint hwnd)
    {
        int exStyle = (int)GetWindowLong(hwnd, GWL.GWL_EXSTYLE);

        exStyle |= (int)WS_EX.TOOLWINDOW;
        exStyle |= (int)WS_EX.NOACTIVATE;
        exStyle &= ~(int)WS_EX.APPWINDOW;

        SetWindowLong(hwnd, GWL.GWL_EXSTYLE, exStyle);
        SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
    }

    public static GUITHREADINFO? GetGuiThreadInfo(uint threadId = 0)
    {
        var info = new GUITHREADINFO();
        info.cbSize = Marshal.SizeOf(info);

        var result = GetGUIThreadInfo(threadId, ref info);
        return result ? info : null;
    }
}
