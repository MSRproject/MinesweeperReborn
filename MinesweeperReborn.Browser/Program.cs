using Avalonia;
using Avalonia.Browser;
using MinesweeperReborn.Browser;
using System.Threading.Tasks;

internal sealed class Program
{
    private static Task Main(string[] args) =>
        BuildAvaloniaApp().WithInterFont().StartBrowserAppAsync("out");

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>();
}
