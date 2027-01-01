using MinesweeperReborn.Localization;
using System;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace MinesweeperReborn;

internal static class BrowserUpdate
{
    private const string LatestReleaseUrl =
        "https://api.github.com/repos/vgeri108/MinesweeperReborn/releases/latest";
    private const string ReleasesPageUrl =
        "https://github.com/vgeri108/MinesweeperReborn/releases/latest";

    public static async Task CheckAsync(bool automatic)
    {
        try
        {
            using HttpClient client = new() { Timeout = TimeSpan.FromSeconds(8) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("MinesweeperReborn");
            using HttpResponseMessage response = await client.GetAsync(LatestReleaseUrl);
            response.EnsureSuccessStatusCode();
            using JsonDocument release = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            string tag = release.RootElement.GetProperty("tag_name").GetString()
                ?? throw new InvalidDataException(Strings.MissingReleaseTag);
            Version installed = Assembly.GetExecutingAssembly().GetName().Version
                ?? throw new InvalidOperationException(Strings.AppVersionUnavailable);
            if (!Version.TryParse(tag.TrimStart('v', 'V'), out Version? latest))
                throw new InvalidDataException(string.Format(Strings.InvalidReleaseVersion, tag));

            if (latest <= installed)
            {
                if (!automatic)
                    await MobileMessageView.ShowAsync(Strings.UpdateTitle, Strings.LatestVersionInstalled);
                return;
            }

            if (await MobileMessageView.ConfirmAsync(
                    Strings.UpdateAvailable,
                    string.Format(Strings.UpdatePrompt, tag, string.Empty)) == true)
                await MobileNavigation.LaunchUriAsync(new Uri(ReleasesPageUrl));
        }
        catch (Exception error) when (
            error is HttpRequestException or OperationCanceledException or JsonException or
            InvalidDataException or InvalidOperationException)
        {
            if (!automatic)
                await MobileMessageView.ShowAsync(Strings.UpdateError, error.Message);
        }
    }
}
