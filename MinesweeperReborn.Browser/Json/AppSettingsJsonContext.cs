using System.Text.Json.Serialization;

namespace MinesweeperReborn;

[JsonSerializable(typeof(AppSettingsData))]
internal partial class AppSettingsJsonContext : JsonSerializerContext
{
}
