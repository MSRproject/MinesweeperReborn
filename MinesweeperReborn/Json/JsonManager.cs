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

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace MinesweeperReborn
{
    internal class JsonManager
    {
        private const string BrowserSettingsKey = "minesweeper.settings";
        private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "AppSettings.json");

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static bool HasSavedSettings { get; private set; }

        public static void Save()
        {
#if BROWSER
            BrowserInterop.SetItem(
                BrowserSettingsKey,
                JsonSerializer.Serialize(CreateSettingsData(), AppSettingsJsonContext.Default.AppSettingsData));
#else
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(_path, JsonSerializer.Serialize(CreateSettingsData(), _jsonOptions));
#endif
            HasSavedSettings = true;
        }

        public static AppSettingsData Load()
        {
#if BROWSER
            string? json = BrowserInterop.GetItem(BrowserSettingsKey);
            if (json is null)
            {
                HasSavedSettings = false;
                return CreateSettingsData();
            }
#else
            if (!File.Exists(_path))
            {
                HasSavedSettings = false;
                return CreateSettingsData();
            }

            string json = File.ReadAllText(_path);
#endif
#if BROWSER
            AppSettingsData? data = JsonSerializer.Deserialize(json, AppSettingsJsonContext.Default.AppSettingsData);
#else
            AppSettingsData? data = JsonSerializer.Deserialize<AppSettingsData>(json, _jsonOptions);
#endif

            if (data == null) throw new InvalidDataException("Hiba a fájl olvasása közben.");

            HasSavedSettings = true;
            AppSettings.SaveFolder = data.SaveFolder;
            AppSettings.SaveFileOnExit = data.SaveFileOnExit;
            AppSettings.CurrentTheme = data.CurrentTheme;
            GameDetails.Height = data.LastGameHeight;
            GameDetails.Width = data.LastGameWidth;
            GameDetails.MineCount = data.LastGameMineCount;
            AppSettings.Sounds = data.Sounds;
            AppSettings.Tips = data.Tips;
            AppSettings.AlwaysContinueSavedGame = data.AlwaysContinueSavedGame;
            AppSettings.AlwaysSaveGameOnExit = data.AlwaysSaveGameOnExit;
            AppSettings.EnableQuestionMarks = data.EnableQuestionMarks;
            AppSettings.AutomaticUpdateSearch = data.AutomaticUpdateSearch;
            AppSettings.ThemePreference = data.ThemePreference;
            AppSettings.MineVibration = data.MineVibration;
            AppSettings.ActionVibration = data.ActionVibration;
            AppSettings.LongPressDuration = data.LongPressDuration;

            return data;
        }

        private static AppSettingsData CreateSettingsData() => new()
        {
            SaveFolder = AppSettings.SaveFolder,
            SaveFileOnExit = AppSettings.SaveFileOnExit,
            CurrentTheme = AppSettings.CurrentTheme,
            LastGameHeight = GameDetails.Height,
            LastGameWidth = GameDetails.Width,
            LastGameMineCount = GameDetails.MineCount,
            Sounds = AppSettings.Sounds,
            Tips = AppSettings.Tips,
            AlwaysContinueSavedGame = AppSettings.AlwaysContinueSavedGame,
            AlwaysSaveGameOnExit = AppSettings.AlwaysSaveGameOnExit,
            EnableQuestionMarks = AppSettings.EnableQuestionMarks,
            AutomaticUpdateSearch = AppSettings.AutomaticUpdateSearch,
            ThemePreference = AppSettings.ThemePreference,
            MineVibration = AppSettings.MineVibration,
            ActionVibration = AppSettings.ActionVibration,
            LongPressDuration = AppSettings.LongPressDuration
        };
    }
}
