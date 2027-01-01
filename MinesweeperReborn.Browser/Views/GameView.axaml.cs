using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using MinesweeperCore;
using MinesweeperReborn.Localization;
using MinesweeperReborn.Views;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace MinesweeperReborn;

public partial class GameView : MobileView
{
    private Game game = new(GameDetails.Height, GameDetails.Width, GameDetails.MineCount, GameDetails.Seed);
    public Action StartNewGameEvent => StartNewGame;
    public Action LoadGameEvent => LoadGame;
    private bool closePromptOpen;
    private bool allowClose;
    private bool initialized;
    private bool timerPaused;
    private double pausedTimerSeconds;
    private readonly DispatcherTimer uiTimer = new() { Interval = TimeSpan.FromMilliseconds(100) };
    private MobileTouchInput? mobileTouchInput;

    public override string DisplayTitle => Strings.AppTitle;

    public GameView()
    {
        InitializeComponent();
        ApplyThemeImages();
        uiTimer.Tick += (_, _) =>
        {
            if (!timerPaused)
                Timer.Text = ((int)Math.Max(0, game.ElapsedSeconds - pausedTimerSeconds)).ToString();
        };
        uiTimer.Start();
        AttachedToVisualTree += OnAttachedToVisualTree;
        DrawGameBoard();
        MobileNavigation.BackRequested = HandleBackRequested;
        MobileNavigation.ExitRequested = RequestClose;
    }

    public override void Close(object? result = null) => RequestClose();

    private void ApplyThemeImages()
    {
        RootGrid.Background = new ImageBrush(AssetPaths.LoadBitmap(ThemeManager.Gui.Background))
        {
            Stretch = Stretch.UniformToFill
        };
        ClockImage.Source = AssetPaths.LoadBitmap(ThemeManager.Gui.Clock);
        FlowerImage.Source = AssetPaths.LoadBitmap(ThemeManager.Gui.Flower);
        TimerBox.Background = new SolidColorBrush(ThemeManager.TextBoxBackgroundColor);
        MineCounterBox.Background = new SolidColorBrush(ThemeManager.TextBoxBackgroundColor);
        Timer.Foreground = new SolidColorBrush(ThemeManager.TextBoxTextColor);
        MineCounter.Foreground = new SolidColorBrush(ThemeManager.TextBoxTextColor);
    }

    private async void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (initialized)
            return;

        initialized = true;
        BrowserPersistence.RestoreStatistics();
        BrowserPersistence.RestoreDifficultyNames();
        Directory.CreateDirectory(Path.GetDirectoryName(BrowserPersistence.DifficultyNamesPath)!);
        Game.LoadStatistics(AppSettings.StatisticsPath);

        if (!JsonManager.HasSavedSettings)
        {
            await ShowDialogWithPausedTimer(new FirstStartDifficulty());
            JsonManager.Save();
        }

        StartNewGame();
        if (BrowserSaveGameHelper.IsThereAnySavedGame())
            await AskGameLoad();

        if (AppSettings.AutomaticUpdateSearch)
            Dispatcher.UIThread.Post(() => _ = BrowserUpdate.CheckAsync(automatic: true));
    }

    public async void NewGame_Click(object? sender, RoutedEventArgs e)
    {
        if (game.IsGameOver || game.IsAllCellsAreHidden)
        {
            StartNewGame();
            return;
        }

        NewGame_MenuDialog dialog = new();
        await ShowDialogWithPausedTimer(dialog);
        if (dialog.Selected == "StartNew")
            StartNewGame();
    }

    private void StartNewGame()
    {
        Sounds.PlayStart();
        game = new Game(GameDetails.Height, GameDetails.Width, GameDetails.MineCount, GameDetails.Seed);
        pausedTimerSeconds = 0;
        GameStatus.Text = string.Empty;
        DrawGameBoard();
    }

    public void LoadGame() => LoadGame(AppSettings.SaveFileOnExit);

    private void LoadGame(string path)
    {
        game = Game.Load(path);
        pausedTimerSeconds = 0;
        GameStatus.Text = string.Empty;
        DrawGameBoard();
    }

    private async void OnGameOver()
    {
        MobileView result = game.Result == Game.GameStatus.Win
            ? new GameWin(game, StartNewGameEvent, CloseApplication)
            : new GameLose(game, StartNewGameEvent, ReplayGame, CloseApplication);
        await ShowDialogWithPausedTimer(result);
    }

    private void ReplayGame()
    {
        string replayPath = Path.Combine(Path.GetTempPath(), $"MinesweeperReplay-{Guid.NewGuid():N}.mine");
        try
        {
            game.Save(replayPath);
            JsonObject replayData = JsonNode.Parse(File.ReadAllText(replayPath))?.AsObject()
                ?? throw new InvalidDataException("The saved game replay is invalid.");
            replayData["TimerSeconds"] = 0;
            JsonArray statuses = replayData["Status"] as JsonArray
                ?? throw new InvalidDataException("The saved game replay has no board state.");
            foreach (JsonArray row in statuses)
            {
                for (int column = 0; column < row.Count; column++)
                    row[column] = 0;
            }

            File.WriteAllText(replayPath, replayData.ToJsonString());
            game = Game.Load(replayPath);
        }
        finally
        {
            if (File.Exists(replayPath))
                File.Delete(replayPath);
        }

        pausedTimerSeconds = 0;
        DrawGameBoard();
    }

    public async void Stats_Click(object? sender, RoutedEventArgs e) =>
        await ShowDialogWithPausedTimer(new Stats(game));

    public async void Settings_Click(object? sender, RoutedEventArgs e) =>
        await ShowDialogWithPausedTimer(new Settings(game, StartNewGameEvent));

    private async void ApplicationSettings_Click(object? sender, RoutedEventArgs e)
    {
        AppSettingsMenu settings = new();
        await ShowDialogWithPausedTimer(settings);
        if (settings.RestartRequested)
            BrowserInterop.Reload();
    }

    public async void AppearanceMenu_Click(object? sender, RoutedEventArgs e)
    {
        await ShowDialogWithPausedTimer(new ThemeSelect());
        ApplyThemeImages();
        DrawGameBoard();
    }

    private void DrawGameBoard()
    {
        Draw boardDraw = new(game, GameBoard, MineCounter, OnGameOver, boardChanged: PersistGameIfNeeded);
        mobileTouchInput?.Dispose();
        mobileTouchInput = MobileTouchInput.Attach(
            GameBoard,
            BoardScrollViewer,
            BoardTransform,
            BoardBaseViewbox,
            game,
            boardDraw.DrawBoard,
            OnGameOver,
            PersistGameIfNeeded);
    }

    private void PersistGameIfNeeded()
    {
        if (!AppSettings.AlwaysSaveGameOnExit)
            return;

        if (game.IsGameOver)
            BrowserSaveGameHelper.DeleteSave();
        else
            BrowserSaveGameHelper.SaveGame(game);
    }

    public void Exit_Click(object? sender, RoutedEventArgs e) => RequestClose();

    public async void CheckForUpdates_Click(object? sender, RoutedEventArgs e) =>
        await BrowserUpdate.CheckAsync(automatic: false);

    public async void Help_Click(object? sender, RoutedEventArgs e) =>
        await ShowDialogWithPausedTimer(new Help());

    private async Task ShowDialogWithPausedTimer(MobileView view)
    {
        Game currentGame = game;
        Stopwatch duration = Stopwatch.StartNew();
        timerPaused = true;
        try
        {
            await MobileNavigation.ShowDialogAsync(view);
        }
        finally
        {
            duration.Stop();
            if (ReferenceEquals(currentGame, game) && !currentGame.IsGameOver)
                pausedTimerSeconds += duration.Elapsed.TotalSeconds;
            timerPaused = false;
        }
    }

    private void CloseApplication() => RequestClose();

    public async void About_Click(object? sender, RoutedEventArgs e) =>
        await ShowDialogWithPausedTimer(new About());

    public async void MoreGames_Click(object? sender, RoutedEventArgs e) =>
        await MobileNavigation.LaunchUriAsync(new Uri("https://github.com/vgeri108"));

    private bool HandleBackRequested()
    {
        RequestClose();
        return true;
    }

    private async void RequestClose()
    {
        if (allowClose || closePromptOpen)
            return;

        if (game.IsAllCellsAreHidden || game.IsGameOver)
        {
            FinishClosing();
            return;
        }

        closePromptOpen = true;
        try
        {
            SaveGame_CloseDialog dialog = new(game);
            await ShowDialogWithPausedTimer(dialog);
            if (!dialog.IsCanceled)
                FinishClosing();
        }
        finally
        {
            closePromptOpen = false;
        }
    }

    private void FinishClosing()
    {
        if (allowClose)
            return;

        allowClose = true;
        uiTimer.Stop();
        if (AppSettings.AlwaysSaveGameOnExit && !game.IsGameOver && game.ElapsedSeconds > 0)
            BrowserSaveGameHelper.SaveGame(game);
        JsonManager.Save();
        GameStatus.Text = Strings.BrowserExitInstruction;
    }

    private async Task AskGameLoad()
    {
        if (!AppSettings.AlwaysContinueSavedGame)
            await ShowDialogWithPausedTimer(new LoadGame_OpenDialog(game, LoadGameEvent));
        else
            LoadGame();
    }
}
