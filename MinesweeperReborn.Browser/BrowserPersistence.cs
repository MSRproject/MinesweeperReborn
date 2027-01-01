using MinesweeperCore;
using System;
using System.IO;

namespace MinesweeperReborn;

internal static class BrowserPersistence
{
    private const string SavedGameKey = "minesweeper.saved-game";
    private const string StatisticsKey = "minesweeper.statistics";
    private const string DifficultyNamesKey = "minesweeper.difficulty-names";

    public static string DifficultyNamesPath { get; } =
        Path.Combine(Path.GetTempPath(), "MinesweeperReborn", "DifficultyNames.json");

    public static void RestoreStatistics() => RestoreFile(StatisticsKey, AppSettings.StatisticsPath);
    public static void SaveStatistics() => StoreFile(StatisticsKey, AppSettings.StatisticsPath);
    public static void RestoreDifficultyNames() => RestoreFile(DifficultyNamesKey, DifficultyNamesPath);
    public static void SaveDifficultyNames() => StoreFile(DifficultyNamesKey, DifficultyNamesPath);

    public static bool IsThereAnySavedGame()
    {
        RestoreFile(SavedGameKey, AppSettings.SaveFileOnExit);
        return File.Exists(AppSettings.SaveFileOnExit);
    }

    public static void SaveGame(Game game)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(AppSettings.SaveFileOnExit)!);
        game.Save(AppSettings.SaveFileOnExit);
        StoreFile(SavedGameKey, AppSettings.SaveFileOnExit);
    }

    public static void DeleteSavedGame()
    {
        if (File.Exists(AppSettings.SaveFileOnExit))
            File.Delete(AppSettings.SaveFileOnExit);
        BrowserInterop.RemoveItem(SavedGameKey);
    }

    private static void RestoreFile(string key, string path)
    {
        string? contents = BrowserInterop.GetItem(key);
        if (contents is null)
            return;

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, contents);
    }

    private static void StoreFile(string key, string path)
    {
        if (File.Exists(path))
            BrowserInterop.SetItem(key, File.ReadAllText(path));
    }
}
