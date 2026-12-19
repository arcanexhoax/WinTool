using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinTool.Models;
using WinTool.ViewModels.Shortcuts;

namespace WinTool.Views.Shortcuts;

public partial class ShortcutView : UserControl
{
    public ShortcutViewModel? ViewModel => DataContext as ShortcutViewModel;

    public ShortcutView()
    {
        InitializeComponent();

        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args) => Bindings.Update();

    private FontIcon GetFontIcon(string? glyph) => new() { Glyph = (string)Application.Current.Resources[glyph] };

    private Visibility GetShortcutVisibility(Shortcut? shortcut) => shortcut is not null ? Visibility.Visible : Visibility.Collapsed;

    private Visibility GetNotSpecifiedVisibility(Shortcut? shortcut) => shortcut is null ? Visibility.Visible : Visibility.Collapsed;
}
