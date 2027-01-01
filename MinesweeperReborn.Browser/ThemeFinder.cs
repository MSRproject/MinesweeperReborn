using MinesweeperCore;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace MinesweeperReborn;

internal static class ThemeFinder
{
    private static readonly string[] BuiltInThemes = { "Default", "DefClassic", "Microsoft" };

    public static List<string> GetThemeList() => new(BuiltInThemes);

    public static string GetThemeNameFromJson(string themeFolder)
    {
        ThemeConfig config = GetThemeConfig(themeFolder);
        return string.IsNullOrWhiteSpace(config.ThemeName) ? themeFolder : config.ThemeName;
    }

    public static string GetThemeCreatorFromJson(string themeFolder) =>
        GetThemeConfig(themeFolder).Creator ?? string.Empty;

    public static string GetThemeDescriptionFromJson(string themeFolder) =>
        GetThemeConfig(themeFolder).Description ?? string.Empty;

    public static string GetThemeLicenseNameFromJson(string themeFolder) =>
        GetThemeConfig(themeFolder).LicenseName ?? string.Empty;

    public static string GetThemeLicenseUrlFromJson(string themeFolder) =>
        GetThemeConfig(themeFolder).LicenseUrl ?? string.Empty;

    public static string GetThemeImageFromJson(string themeFolder)
    {
        ThemeConfig config = GetThemeConfig(themeFolder);
        return string.IsNullOrWhiteSpace(config.ThemeImage)
            ? config.Statuses[CellStatus.Covered]
            : config.ThemeImage;
    }

    public static string GetThemeImagePath(string themeFolder) =>
        AssetPaths.GetPath("Themes", themeFolder, GetThemeImageFromJson(themeFolder));

    private static ThemeConfig GetThemeConfig(string themeFolder)
    {
        if (System.Array.IndexOf(BuiltInThemes, themeFolder) < 0)
            throw new InvalidDataException($"Unknown built-in theme '{themeFolder}'.");

        using Stream stream = AssetPaths.OpenRead(
            AssetPaths.GetPath("Themes", themeFolder, "ThemeConfig.json"));
        ThemeConfig? config = JsonSerializer.Deserialize(stream, ThemeConfigJsonContext.Default.ThemeConfig);
        return config ?? throw new InvalidDataException($"The '{themeFolder}' theme configuration is empty.");
    }
}
