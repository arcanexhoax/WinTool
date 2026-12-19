using GlobalKeyInterceptor;
using GlobalKeyInterceptor.Utils;
using Microsoft.UI.Xaml.Controls;
using System;
using WinRT.Interop;
using WinTool.Models;
using WinTool.Native;
using WinTool.ViewModels.Shortcuts;

namespace WinTool.Views.Shortcuts;

public partial class EditShortcutView : ContentDialog
{
    private readonly IInputInterceptor _inputInterceptor;

    private nint _windowHandle;

    public EditShortcutViewModel ViewModel { get; }

    public EditShortcutView(EditShortcutViewModel vm, IInputInterceptor inputInterceptor)
    {
        ViewModel = vm;
        _inputInterceptor = inputInterceptor;

        InitializeComponent();

        Opened += OnOpened;
        Closed += OnClosed;
    }

    private void OnOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        _windowHandle = App.MainWindow is { } window ? WindowNative.GetWindowHandle(window) : nint.Zero;

        ViewModel.SaveCommand.CanExecuteChanged += OnSaveCanExecuteChanged;
        OnSaveCanExecuteChanged(this, EventArgs.Empty);

        _inputInterceptor.KeyChanged += OnKeyChanged;
    }

    private void OnClosed(ContentDialog sender, ContentDialogClosedEventArgs args)
    {
        _inputInterceptor.KeyChanged -= OnKeyChanged;
        ViewModel.SaveCommand.CanExecuteChanged -= OnSaveCanExecuteChanged;
        _windowHandle = nint.Zero;
    }

    private void OnSaveCanExecuteChanged(object? sender, EventArgs e) => IsPrimaryButtonEnabled = ViewModel.SaveCommand.CanExecute(null);

    private void OnKeyChanged(object? sender, KeyChangedEventArgs e)
    {
        if (_windowHandle != nint.Zero && _windowHandle == NativeMethods.GetForegroundWindow())
        {
            e.IsHandled = e.State != ButtonState.Up || !e.Key.IsModifier() || !KeyUtils.IsKeyPressed(e.Key);

            if (e.State == ButtonState.Down)
                DispatcherQueue.TryEnqueue(() => ViewModel.Shortcut = new Shortcut(e.Key, e.Modifier));
        }
    }
}
