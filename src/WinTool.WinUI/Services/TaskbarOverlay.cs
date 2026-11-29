using Microsoft.Extensions.Logging;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using Windows.UI.ViewManagement;
using WinTool.WinUI.Native;
using WinTool.WinUI.Native.Shell;
using WinTool.WinUI.Properties;

namespace WinTool.WinUI.Services;

public partial class TaskbarOverlay : IDisposable
{
    private const uint WM_DPICHANGED = 0x02E0;
    private const uint MSGFLT_ALLOW = 1;

    private readonly ILogger _logger;
    private readonly NativeMethods.SubclassProc _subclassProc;
    private readonly UISettings _uiSettings = new();
    private readonly uint _taskbarButtonCreated;
    private readonly nint _hwnd;

    private ITaskbarList3? _taskbar;
    private TaskbarOverlayIcon _currentIcon;
    private bool _isTaskbarReady;
    private bool _isDisposed;

    public TaskbarOverlay(ILogger<TaskbarOverlay> logger)
    {
        _logger = logger;
        _hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow!);
        _subclassProc = OnWindowMessage;
        _taskbarButtonCreated = NativeMethods.RegisterWindowMessage("TaskbarButtonCreated");

        if (_taskbarButtonCreated == 0)
        {
            _logger.LogWarning(new Win32Exception(Marshal.GetLastWin32Error()), "Failed to register the taskbar overlay message");
            return;
        }
        if (!NativeMethods.ChangeWindowMessageFilterEx(_hwnd, _taskbarButtonCreated, MSGFLT_ALLOW, 0))
        {
            _logger.LogWarning(new Win32Exception(Marshal.GetLastWin32Error()), "Failed to allow the taskbar overlay message");
            return;
        }
        if (!NativeMethods.SetWindowSubclass(_hwnd, _subclassProc, 0, 0))
        {
            _logger.LogWarning("Failed to install the taskbar overlay window callback");
            return;
        }

        _uiSettings.ColorValuesChanged += OnColorValuesChanged;
    }

    public void SetUpdateAvailable(bool isUpdateAvailable)
    {
        _currentIcon = isUpdateAvailable ? TaskbarOverlayIcon.Update : TaskbarOverlayIcon.None;
        ApplyOverlay();
    }

    private void ApplyOverlay()
    {
        if (_isDisposed || !_isTaskbarReady)
            return;

        nint icon = 0;

        try
        {
            if (_taskbar is null)
            {
                var type = Type.GetTypeFromCLSID(new Guid("56FDF344-FD6D-11D0-958A-006097C9A090"), true)!;
                _taskbar = (ITaskbarList3)Activator.CreateInstance(type)!;
                _taskbar.HrInit();
            }

            (icon, var description) = CreateIcon();
            _taskbar.SetOverlayIcon(_hwnd, icon, description);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to update the taskbar overlay");

            if (_taskbar is not null)
            {
                Marshal.ReleaseComObject(_taskbar);
                _taskbar = null;
            }
        }
        finally
        {
            if (icon != 0)
                NativeMethods.DestroyIcon(icon);
        }
    }

    private (nint, string?) CreateIcon()
    {
        if (_currentIcon is TaskbarOverlayIcon.None)
            return (nint.Zero, null);

        var (glyphStr, description) = _currentIcon switch
        {
            TaskbarOverlayIcon.Update => ("\uEDAB", Resources.NewVersionAvailable), // SyncBadge12
            _ => throw new ArgumentOutOfRangeException(nameof(_currentIcon), _currentIcon, null)
        };

        float dpi = Math.Max(96, NativeMethods.GetDpiForWindow(_hwnd));
        var size = (int)Math.Ceiling(16 * dpi / 96);

        using var bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

        using var font = new Font("Segoe Fluent Icons", size * 0.75f, FontStyle.Regular, GraphicsUnit.Pixel);
        using var fallbackFont = font.Name == "Segoe Fluent Icons" ? null : new Font("Segoe MDL2 Assets", font.Size, FontStyle.Regular, GraphicsUnit.Pixel);
        using var format = StringFormat.GenericTypographic;
        using var glyph = new GraphicsPath();
        glyph.AddString(glyphStr, (fallbackFont ?? font).FontFamily, (int)FontStyle.Regular, font.Size, PointF.Empty, format);

        var bounds = glyph.GetBounds();
        var accent = _uiSettings.GetColorValue(UIColorType.AccentLight2);
        var isLight = (accent.R * 299 + accent.G * 587 + accent.B * 114) >= 128000;

        using var background = new SolidBrush(Color.FromArgb(accent.R, accent.G, accent.B));
        using var foreground = new SolidBrush(isLight ? Color.Black : Color.White);
        var inset = size / 64f;

        graphics.FillEllipse(background, inset, inset, size - inset * 2, size - inset * 2);
        graphics.PixelOffsetMode = PixelOffsetMode.Default;
        graphics.DrawString(glyphStr, fallbackFont ?? font, foreground, new PointF((size - bounds.Width) / 2 - bounds.X, (size - bounds.Height) / 2 - bounds.Y), format);

        return (bitmap.GetHicon(), description);
    }

    private nint OnWindowMessage(nint hwnd, uint message, nuint wParam, nint lParam, nuint subclassId, nuint referenceData)
    {
        if (message == _taskbarButtonCreated)
        {
            _isTaskbarReady = true;
            App.Dispatcher.TryEnqueue(ApplyOverlay);
        }
        else if (message == WM_DPICHANGED)
        {
            App.Dispatcher.TryEnqueue(ApplyOverlay);
        }

        return NativeMethods.DefSubclassProc(hwnd, message, wParam, lParam);
    }

    private void OnColorValuesChanged(UISettings sender, object args) => App.Dispatcher.TryEnqueue(ApplyOverlay);

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;
        _uiSettings.ColorValuesChanged -= OnColorValuesChanged;
        NativeMethods.RemoveWindowSubclass(_hwnd, _subclassProc, 0);

        if (_taskbar is not null)
        {
            Marshal.ReleaseComObject(_taskbar);
            _taskbar = null;
        }
    }
}

enum TaskbarOverlayIcon
{
    None,
    Update
}
