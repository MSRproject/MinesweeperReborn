using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MinesweeperReborn.Localization;

namespace MinesweeperReborn.Browser;

public partial class App : Application
{
    public override void Initialize()
    {
        JsonManager.Load();
        LanguageSettings.ApplyAtStartup();
        ThemeManager.LoadTheme(AppSettings.CurrentTheme);
        AvaloniaXamlLoader.Load(this);
        MinesweeperReborn.App.ApplyThemePreference();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
            singleView.MainView = new Views.MainView();

        base.OnFrameworkInitializationCompleted();
    }
}
