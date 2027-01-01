using System.Runtime.InteropServices.JavaScript;

namespace MinesweeperReborn;

internal static partial class BrowserInterop
{
    [JSImport("globalThis.minesweeperBrowser.getItem")]
    internal static partial string? GetItem(string key);

    [JSImport("globalThis.minesweeperBrowser.setItem")]
    internal static partial void SetItem(string key, string value);

    [JSImport("globalThis.minesweeperBrowser.removeItem")]
    internal static partial void RemoveItem(string key);

    [JSImport("globalThis.minesweeperBrowser.openUri")]
    internal static partial void OpenUri(string uri);

    [JSImport("globalThis.minesweeperBrowser.reload")]
    internal static partial void Reload();

    [JSImport("globalThis.minesweeperBrowser.playSound")]
    internal static partial void PlaySound(string base64, string contentType);

    [JSImport("globalThis.minesweeperBrowser.vibrate")]
    internal static partial void Vibrate(int milliseconds);
}
