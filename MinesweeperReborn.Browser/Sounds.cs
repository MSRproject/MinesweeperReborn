using System;
using System.Collections.Generic;
using System.IO;

namespace MinesweeperReborn;

internal static class Sounds
{
    private static readonly Dictionary<string, (string ContentType, string Data)> EncodedSounds = new();

    public static void PlayStart() => Play(ThemeManager.Sounds.Start);
    public static void PlayClick() => Play(ThemeManager.Sounds.Click);
    public static void PlayFlag() => Play(ThemeManager.Sounds.FlagPlace);
    public static void PlayEveryClick() => Play(ThemeManager.Sounds.EveryClick);

    private static void Play(string path)
    {
        if (!AppSettings.Sounds || string.IsNullOrWhiteSpace(path))
            return;

        if (!EncodedSounds.TryGetValue(path, out var encoded))
        {
            using Stream stream = AssetPaths.OpenRead(path);
            using MemoryStream data = new();
            stream.CopyTo(data);
            string contentType = Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".wav" => "audio/wav",
                ".mp3" => "audio/mpeg",
                ".ogg" => "audio/ogg",
                _ => throw new InvalidDataException($"Unsupported sound file: '{path}'.")
            };
            encoded = (contentType, Convert.ToBase64String(data.ToArray()));
            EncodedSounds.Add(path, encoded);
        }

        BrowserInterop.PlaySound(encoded.Data, encoded.ContentType);
    }
}
