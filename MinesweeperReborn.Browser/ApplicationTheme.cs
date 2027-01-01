using Avalonia;
using Avalonia.Styling;
using System;

namespace MinesweeperReborn;

internal static class App
{
    public static void ApplyThemePreference()
    {
        Application app = Application.Current
            ?? throw new InvalidOperationException("The Avalonia application has not been initialized.");

        app.RequestedThemeVariant = AppSettings.ThemePreference switch
        {
            AppThemePreference.Light => ThemeVariant.Light,
            AppThemePreference.Dark => ThemeVariant.Dark,
            _ => ThemeVariant.Default
        };
    }
}
