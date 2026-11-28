using GlobalKeyInterceptor;
using GlobalKeyInterceptor.Utils;
using Microsoft.Extensions.Options;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using System;
using System.Linq;
using Windows.Graphics;
using WinTool.WinUI.Extensions;
using WinTool.WinUI.Native;
using WinTool.WinUI.Options;
using WinTool.WinUI.ViewModels.Features;

namespace WinTool.WinUI.Views.Features;

public partial class InputPopupWindow : Window
{
    private const double AppearAnimTimeMs = 200;
    private const double AppearOffsetY = 20;
    private const double SelectionAnimTimeMs = 150;
    private const double SelectionItemWidth = 48;

    private readonly IKeyInterceptor _keyInterceptor;
    private readonly IOptionsMonitor<SettingsOptions> _settingsOptions;
    private readonly InputPopupViewModel _viewModel;
    private readonly DispatcherTimer _hideTimer = new() { Interval = TimeSpan.FromMilliseconds(1500) };
    private readonly DispatcherTimer _slideTimer = new() { Interval = TimeSpan.FromMilliseconds(16) };
    private readonly nint _handle;

    private int _lastIndicatorIndex = -1;
    private bool _isHiding;
    private bool _flippedAbove;
    private PointInt32 _position;
    private DateTime _slideStart;
    private int _slideFrom;
    private int _slideTo;
    private Storyboard? _selectionAnimation;

    public InputPopupWindow(InputPopupViewModel viewModel, IKeyInterceptor keyInterceptor, IOptionsMonitor<SettingsOptions> settingsOptions)
    {
        InitializeComponent();

        RootBorder.DataContext = _viewModel = viewModel;
        _keyInterceptor = keyInterceptor;
        _settingsOptions = settingsOptions;
        _handle = WinRT.Interop.WindowNative.GetWindowHandle(this);

        var presenter = OverlappedPresenter.CreateForContextMenu();
        presenter.SetBorderAndTitleBar(false, false);
        presenter.IsAlwaysOnTop = true;
        AppWindow.SetPresenter(presenter);
        AppWindow.IsShownInSwitchers = false;
        NativeMethods.ConfigurePopup(_handle);

        _viewModel.ShowPopup += OnShowPopup;
        _keyInterceptor.ShortcutPressed += OnShortcutPressed;
        _hideTimer.Tick += (_, _) => HidePopup();
        _slideTimer.Tick += OnSlideTick;
        Closed += OnClosed;
    }

    private void OnShowPopup(System.Drawing.Point caretPosition)
    {
        _hideTimer.Stop();
        _slideTimer.Stop();

        var wasVisible = AppWindow.IsVisible && !_isHiding;
        _isHiding = false;

        var area = DisplayArea.GetFromPoint(new PointInt32(caretPosition.X, caretPosition.Y), DisplayAreaFallback.Nearest).WorkArea;
        // moving first lets WinUI update its DPI before sizing the content.
        AppWindow.Move(new PointInt32(caretPosition.X, caretPosition.Y));

        var scale = NativeMethods.GetDpiForWindow(_handle) / 96.0;
        var width = (int)Math.Ceiling(((_viewModel.AllLanguages?.Count ?? 0) * SelectionItemWidth + 2) * scale);
        var height = (int)Math.Ceiling(40 * scale);

        _flippedAbove = caretPosition.Y + height > area.Y + area.Height;
        _position = new PointInt32(Math.Clamp(caretPosition.X, area.X, Math.Max(area.X, area.X + area.Width - width)), Math.Clamp(_flippedAbove ? caretPosition.Y - height : caretPosition.Y, area.Y, Math.Max(area.Y, area.Y + area.Height - height)));
        AppWindow.MoveAndResize(new RectInt32(_position.X, _position.Y, width, height));
        UpdateSelectionIndicatorPosition(wasVisible);

        if (!wasVisible && _settingsOptions.CurrentValue.AnimationMode.ShouldAnimate)
            StartSlide(_position.Y + (int)((_flippedAbove ? AppearOffsetY : -AppearOffsetY) * scale), _position.Y);

        AppWindow.Show(false);
        _hideTimer.Start();
    }

    private void OnShortcutPressed(object? sender, ShortcutPressedEventArgs e)
    {
        if (e.Shortcut.Modifier is KeyModifier.Shift or KeyModifier.None
            && !e.Shortcut.Key.IsModifier
            && e.Shortcut.State is KeyState.Down)
        {
            DispatcherQueue.TryEnqueue(HidePopup);
        }
    }

    private void HidePopup()
    {
        _hideTimer.Stop();

        if (!AppWindow.IsVisible || _isHiding)
            return;

        _isHiding = true;

        if (_settingsOptions.CurrentValue.AnimationMode.ShouldAnimate)
        {
            var scale = NativeMethods.GetDpiForWindow(_handle) / 96.0;
            StartSlide(AppWindow.Position.Y, _position.Y + (int)((_flippedAbove ? AppearOffsetY : -AppearOffsetY) * scale));
        }
        else
        {
            _slideTimer.Stop();
            AppWindow.Hide();
            _isHiding = false;
        }
    }

    private void StartSlide(int from, int to)
    {
        _slideFrom = from;
        _slideTo = to;
        _slideStart = DateTime.UtcNow;
        AppWindow.Move(new PointInt32(_position.X, from));
        _slideTimer.Start();
    }

    private void OnSlideTick(object? sender, object e)
    {
        double progress = Math.Clamp((DateTime.UtcNow - _slideStart).TotalMilliseconds / AppearAnimTimeMs, 0, 1);
        double eased = _isHiding ? progress * progress : 1 - (1 - progress) * (1 - progress);
        AppWindow.Move(new PointInt32(_position.X, (int)Math.Round(_slideFrom + (_slideTo - _slideFrom) * eased)));

        if (progress < 1)
            return;

        _slideTimer.Stop();

        if (_isHiding)
        {
            AppWindow.Hide();
            _isHiding = false;
        }
    }

    private void UpdateSelectionIndicatorPosition(bool wasVisible)
    {
        int selectedIndex = _viewModel.AllLanguages?
            .ToList()
            .FindIndex(language => language.IsSelected) ?? -1;

        if (selectedIndex < 0)
            return;

        double targetX = selectedIndex * SelectionItemWidth;

        if (_lastIndicatorIndex < 0 || !wasVisible || !_settingsOptions.CurrentValue.AnimationMode.ShouldAnimate)
        {
            _selectionAnimation?.Stop();
            SelectionTranslate.X = targetX;
            AccentScale.ScaleX = 1;
        }
        else if (selectedIndex != _lastIndicatorIndex)
        {
            AnimateSelectionIndicator(targetX);
        }

        _lastIndicatorIndex = selectedIndex;
    }

    private void AnimateSelectionIndicator(double targetX)
    {
        double from = SelectionTranslate.X;

        _selectionAnimation?.Stop();
        SelectionTranslate.X = from;

        var duration = new Duration(TimeSpan.FromMilliseconds(SelectionAnimTimeMs));
        var slide = new DoubleAnimationUsingKeyFrames { Duration = duration };
        slide.KeyFrames.Add(new SplineDoubleKeyFrame { Value = targetX, KeyTime = KeyTime.FromTimeSpan(duration.TimeSpan), KeySpline = new KeySpline { ControlPoint1 = new Windows.Foundation.Point(0.8, 0), ControlPoint2 = new Windows.Foundation.Point(0.2, 1) } });

        var squeeze = new DoubleAnimationUsingKeyFrames { Duration = duration };
        squeeze.KeyFrames.Add(new SplineDoubleKeyFrame { Value = 0.6, KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(SelectionAnimTimeMs * 0.167)), KeySpline = new KeySpline { ControlPoint1 = new Windows.Foundation.Point(0, 0), ControlPoint2 = new Windows.Foundation.Point(0, 1) } });
        squeeze.KeyFrames.Add(new LinearDoubleKeyFrame { Value = 0.6, KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(SelectionAnimTimeMs * 0.667)) });
        squeeze.KeyFrames.Add(new SplineDoubleKeyFrame { Value = 1, KeyTime = KeyTime.FromTimeSpan(duration.TimeSpan), KeySpline = new KeySpline { ControlPoint1 = new Windows.Foundation.Point(0, 0), ControlPoint2 = new Windows.Foundation.Point(0, 1) } });

        Storyboard.SetTarget(slide, SelectionTranslate);
        Storyboard.SetTargetProperty(slide, nameof(TranslateTransform.X));
        Storyboard.SetTarget(squeeze, AccentScale);
        Storyboard.SetTargetProperty(squeeze, nameof(ScaleTransform.ScaleX));

        _selectionAnimation = new Storyboard();
        _selectionAnimation.Children.Add(slide);
        _selectionAnimation.Children.Add(squeeze);
        _selectionAnimation.Begin();
    }

    private void OnClosed(object sender, WindowEventArgs args)
    {
        _viewModel.ShowPopup -= OnShowPopup;
        _keyInterceptor.ShortcutPressed -= OnShortcutPressed;

        _hideTimer.Stop();
        _slideTimer.Stop();
        _selectionAnimation?.Stop();
    }
}
