using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.IO;
using System.Linq;

namespace MinesweeperReborn;

internal static class AssetPaths
{
    public static string GetPath(params string[] relativeSegments)
    {
        string path = string.Join(
            "/",
            relativeSegments
                .SelectMany(segment => segment.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries))
                .Select(Uri.EscapeDataString));
        return $"avares://MinesweeperReborn.Browser/Assets/{path}";
    }

    public static Stream OpenRead(string path) => AssetLoader.Open(new Uri(path));

    public static Bitmap LoadBitmap(string path)
    {
        using Stream stream = OpenRead(path);
        return new Bitmap(stream);
    }
}
