using MinesweeperCore;
using System.IO;

namespace MinesweeperReborn;

internal static class BrowserSaveGameHelper
{
    public static bool IsThereAnySavedGame() => BrowserPersistence.IsThereAnySavedGame();

    public static void SaveGame(Game game) => BrowserPersistence.SaveGame(game);

    public static void DeleteSave() => BrowserPersistence.DeleteSavedGame();
}
