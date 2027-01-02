/*
 * Copyright (C) 2026 vgeri108
 *
 * This file is part of MinesweeperReborn.
 *
 * MinesweeperReborn is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, version 3 only.
 *
 * MinesweeperReborn is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
 * See the GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with MinesweeperReborn. If not, see <https://www.gnu.org/licenses/>.
 */

using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MinesweeperCore;
using MinesweeperReborn.Localization;
using System;

namespace MinesweeperReborn.Views
{
    public partial class Settings : MobileView
    {
        public override string DisplayTitle => Strings.Settings;

        public bool NeedNewGame { get; private set; } = false;
        public bool ContinueTimer { get; private set; } = false;
        private int MaxMines;
        private Game game;
        private readonly Action StartNewGame;
        public Settings(Game _game, Action startNewGame)
        {
            InitializeComponent();
            game = _game;

            Sounds.IsChecked = AppSettings.Sounds;
            Tips.IsChecked = AppSettings.Tips;
            ContinueSaved.IsChecked = AppSettings.AlwaysContinueSavedGame;
            SaveExit.IsChecked = AppSettings.AlwaysSaveGameOnExit;
            QuestionMarks.IsChecked = AppSettings.EnableQuestionMarks;
            SafeStart.IsChecked = CoreSettings.SafeStart;
            tbHeight.Text = game.Height.ToString();
            tbWidth.Text = game.Width.ToString();
            tbMines.Text = game.MineCount.ToString();

            if (game.Height == PredefinedDifficulty.Get(Difficulty.Beginner).Height &&
                game.Width == PredefinedDifficulty.Get(Difficulty.Beginner).Width &&
                game.MineCount == PredefinedDifficulty.Get(Difficulty.Beginner).Mines)
            {
                Easy.IsChecked = true;
            }
            else if (game.Height == PredefinedDifficulty.Get(Difficulty.Intermediate).Height &&
                game.Width == PredefinedDifficulty.Get(Difficulty.Intermediate).Width &&
                game.MineCount == PredefinedDifficulty.Get(Difficulty.Intermediate).Mines)
            {
                Intermediate.IsChecked = true;
            }
            else if (game.Height == PredefinedDifficulty.Get(Difficulty.Expert).Height &&
                game.Width == PredefinedDifficulty.Get(Difficulty.Expert).Width &&
                game.MineCount == PredefinedDifficulty.Get(Difficulty.Expert).Mines)
            {
                Advanced.IsChecked = true;
            }
            else
            {
                rbCustom.IsChecked = true;
            }
            CalcMaxMines();
            StartNewGame = startNewGame;
        }

        private void CalcMaxMines()
        {
            int height = int.TryParse(tbHeight.Text, out int parsedHeight) ? parsedHeight : 9;
            int width = int.TryParse(tbWidth.Text, out int parsedWidth) ? parsedWidth : 9;
            MaxMines = Math.Max(10, (int)Math.Round(height * width * 0.80));
            MineCountText.Text = string.Format(Strings.MinesRange, 10, MaxMines);
        }
        private void tbHeight_TextChanged(object? sender, TextChangedEventArgs e)
        {
            string text = tbHeight.Text ?? string.Empty;
            if ((!int.TryParse(text, out _) || text.Contains(' ')) && text.Length > 0)
            {
                tbHeight.Text = text.Remove(text.Length - 1);
                tbHeight.CaretIndex = tbHeight.Text.Length;
            }
        }

        private void tbHeight_LostFocus(object? sender, RoutedEventArgs e)
        {
            int height = int.TryParse(tbHeight.Text, out int parsedHeight) ? parsedHeight : 9;
            tbHeight.Text = Math.Clamp(height, 9, 24).ToString();
            CalcMaxMines();
        }

        private void tbWidth_TextChanged(object? sender, TextChangedEventArgs e)
        {
            string text = tbWidth.Text ?? string.Empty;
            if ((!int.TryParse(text, out _) || text.Contains(' ')) && text.Length > 0)
            {
                tbWidth.Text = text.Remove(text.Length - 1);
                tbWidth.CaretIndex = tbWidth.Text.Length;
            }
        }

        private void tbWidth_LostFocus(object? sender, RoutedEventArgs e)
        {
            int width = int.TryParse(tbWidth.Text, out int parsedWidth) ? parsedWidth : 9;
            tbWidth.Text = Math.Clamp(width, 9, 30).ToString();
            CalcMaxMines();
        }

        private void tbMines_TextChanged(object? sender, TextChangedEventArgs e)
        {
            string text = tbMines.Text ?? string.Empty;
            if ((!int.TryParse(text, out _) || text.Contains(' ')) && text.Length > 0)
            {
                tbMines.Text = text.Remove(text.Length - 1);
                tbMines.CaretIndex = tbMines.Text.Length;
            }
        }

        private void tbMines_LostFocus(object? sender, RoutedEventArgs e)
        {
            int mines = int.TryParse(tbMines.Text, out int parsedMines) ? parsedMines : 10;
            tbMines.Text = Math.Clamp(mines, 10, MaxMines).ToString();
        }

        private async void OK_Click(object? sender, RoutedEventArgs e)
        {
            if (rbCustom.IsChecked != true)
            {
                if (Easy.IsChecked == true)
                {
                    GameDetails.Height = PredefinedDifficulty.Get(Difficulty.Beginner).Height;
                    GameDetails.Width = PredefinedDifficulty.Get(Difficulty.Beginner).Width;
                    GameDetails.MineCount = PredefinedDifficulty.Get(Difficulty.Beginner).Mines;
                }

                if (Intermediate.IsChecked == true)
                {
                    GameDetails.Height = PredefinedDifficulty.Get(Difficulty.Intermediate).Height;
                    GameDetails.Width = PredefinedDifficulty.Get(Difficulty.Intermediate).Width;
                    GameDetails.MineCount = PredefinedDifficulty.Get(Difficulty.Intermediate).Mines;
                }

                if (Advanced.IsChecked == true)
                {
                    GameDetails.Height = PredefinedDifficulty.Get(Difficulty.Expert).Height;
                    GameDetails.Width = PredefinedDifficulty.Get(Difficulty.Expert).Width;
                    GameDetails.MineCount = PredefinedDifficulty.Get(Difficulty.Expert).Mines;
                }
            }
            else
            {
                if (!int.TryParse(tbHeight.Text, out int height) ||
                    !int.TryParse(tbWidth.Text, out int width) ||
                    !int.TryParse(tbMines.Text, out int mines))
                {
                    await MobileMessageView.ShowAsync(Strings.Settings, Strings.InvalidCustomDifficulty);
                    return;
                }

                if (height < 9 || height > 24 || width < 9 || width > 30 ||
                    mines < 10 || mines > (int)Math.Round(height * width * 0.80))
                {
                    await MobileMessageView.ShowAsync(Strings.Settings, Strings.InvalidCustomDifficulty);
                    return;
                }

                GameDetails.Height = height;
                GameDetails.Width = width;
                GameDetails.MineCount = mines;
            }

            AppSettings.Sounds = Sounds.IsChecked == true;
            AppSettings.Tips = Tips.IsChecked == true;
            AppSettings.AlwaysContinueSavedGame = ContinueSaved.IsChecked == true;
            AppSettings.AlwaysSaveGameOnExit = SaveExit.IsChecked == true;
            AppSettings.EnableQuestionMarks = QuestionMarks.IsChecked == true;
            CoreSettings.SafeStart = SafeStart.IsChecked == true;

            if (game.Height != GameDetails.Height || game.Width != GameDetails.Width || game.MineCount != GameDetails.MineCount) NeedNewGame = true;


            if (NeedNewGame && !game.IsAllCellsAreHidden)
            {
                NewGame_SettingsDialog newGame_SettingsDialog = new NewGame_SettingsDialog();
                await MobileNavigation.ShowDialogAsync(newGame_SettingsDialog);

                if (newGame_SettingsDialog.Selected == "Cancel")
                {
                    ContinueTimer = true;
                }
                if (newGame_SettingsDialog.Selected == "OnNextGame")
                {
                    ContinueTimer = true;
                }
                if (newGame_SettingsDialog.Selected == "StartNew")
                {
                    StartNewGame();
                }
            }
            else
            {
                if (game.IsAllCellsAreHidden) StartNewGame();
            }
            JsonManager.Save();
            Close();
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}