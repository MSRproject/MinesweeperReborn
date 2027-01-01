/*
 * Copyright (C) 2026-2027 vgeri108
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
using Avalonia.Input;
using MinesweeperCore;
using System;

namespace MinesweeperReborn
{
    internal class ButtonClicks
    {
        private readonly Game game;
        private readonly Action drawBoard;
        private readonly Action gameOver;
        private readonly Action? boardChanged;
        private bool gameStarted;
        private bool gameOverHandled;

        public ButtonClicks(Game game, Action drawBoard, Action gameOver, Action? boardChanged = null)
        {
            this.game = game;
            this.drawBoard = drawBoard;
            this.gameOver = gameOver;
            this.boardChanged = boardChanged;
        }

        public void Button_LeftClick(object? sender, PointerPressedEventArgs e)
        {
            if (e.Pointer.Type == PointerType.Touch)
                return;

            if (e.GetCurrentPoint(null).Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed)
                return;

            if (sender is not Button { Tag: Point point })
                return;

            if (!gameStarted)
            {
                Sounds.PlayClick();
                gameStarted = true;
            }
            else
            {
                Sounds.PlayEveryClick();
            }

#if BROWSER
            if (game.Status[(int)point.X, (int)point.Y] is CellStatus.Covered or CellStatus.Questioned
                && AppSettings.MineVibration > 0)
                BrowserInterop.Vibrate(AppSettings.MineVibration);
#endif
            game.Dig((int)point.X, (int)point.Y);
            drawBoard();
            boardChanged?.Invoke();
            HandleGameOver();

            e.Handled = true;
        }

        public void Button_RightClick(object? sender, PointerPressedEventArgs e)
        {
            if (e.Pointer.Type == PointerType.Touch)
                return;

            if (e.GetCurrentPoint(null).Properties.PointerUpdateKind != PointerUpdateKind.RightButtonPressed)
                return;

            if (sender is not Button { Tag: Point point })
                return;

            Sounds.PlayFlag();

            int row = (int)point.X;
            int column = (int)point.Y;
#if BROWSER
            if (game.Status[row, column] != CellStatus.Uncovered && AppSettings.ActionVibration > 0)
                BrowserInterop.Vibrate(AppSettings.ActionVibration);
#endif
            game.Cycle(row, column);
            if (!AppSettings.EnableQuestionMarks && game.Status[row, column] == CellStatus.Questioned)
                game.Cycle(row, column);

            drawBoard();
            boardChanged?.Invoke();
            HandleGameOver();

            e.Handled = true;
        }

        public void Button_DoubleClick(object? sender, TappedEventArgs e)
        {
            if (e.Pointer.Type == PointerType.Touch)
                return;

            if (sender is not Button { Tag: Point point })
                return;

            game.EasyMine((int)point.X, (int)point.Y);
            drawBoard();
            boardChanged?.Invoke();
            HandleGameOver();

            e.Handled = true;
        }

        public void HandleGameOver()
        {
            if (!game.IsGameOver || gameOverHandled)
                return;

#if BROWSER
            game.SaveStatistics(AppSettings.StatisticsPath);
            Statistics.Save(AppSettings.StatisticsPath);
            BrowserPersistence.SaveStatistics();
#else
            if (!OperatingSystem.IsBrowser())
            {
                game.SaveStatistics(AppSettings.StatisticsPath);
                Statistics.Save(AppSettings.StatisticsPath);
            }
#endif
            gameOverHandled = true;
            gameOver();
        }
    }
}
