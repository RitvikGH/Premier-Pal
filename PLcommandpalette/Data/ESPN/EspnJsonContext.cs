using System.Text.Json;
using System.Text.Json.Serialization;

namespace PLcommandpalette.Data.Espn;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(EspnScoreboardResponse))]
[JsonSerializable(typeof(EspnStandingsResponse))]
internal sealed partial class EspnJsonContext : JsonSerializerContext
{
}
