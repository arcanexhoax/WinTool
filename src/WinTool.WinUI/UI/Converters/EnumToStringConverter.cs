using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace WinTool.WinUI.UI.Converters;

// Enums don't work with ComboBoxes properly: https://github.com/microsoft/microsoft-ui-xaml/issues/5922
public partial class EnumToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return value is Enum mode ? mode.ToString() : DependencyProperty.UnsetValue;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        return value is string text && targetType.IsEnum && Enum.TryParse(targetType, text, out var result)
            ? result
            : DependencyProperty.UnsetValue;
    }
}
