using GlobalKeyInterceptor;
using GlobalKeyInterceptor.Utils;
using System;
using System.Diagnostics.CodeAnalysis;

namespace WinTool.WinUI.Models;

public record Shortcut(Key Key, KeyModifier Modifier)
{
    public static Shortcut Parse(string value)
    {
        if (!TryParse(value, out var shortcut))
            throw new FormatException($"Invalid shortcut: {value}");

        return shortcut;
    }

    public static bool TryParse(string? value, [NotNullWhen(true)] out Shortcut? shortcut)
    {
        shortcut = null;

        if (value is null || !ShortcutUtils.TryParse(value, out var key, out var modifier))
            return false;

        shortcut = new Shortcut(key, modifier);
        return true;
    }

    public override string ToString() => ShortcutUtils.ToString(Key, Modifier);
}
