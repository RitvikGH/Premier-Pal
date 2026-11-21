using System.Net.Http.Headers;
using System.Text.Json;
using PLcommandpalette.Models;

namespace PLcommandpalette.Data.Espn;
public sealed class EspnMatchDataProvider : IMatchDataProvider
{
    private const string SiteBase = "https://site.api.espn.com/apis/site/v2/sports/soccer/eng.1";
    private const string V2Base = "https://site.api.espn.com/apis/v2/sports/soccer/eng.1";

    private readonly HttpClient _http;

    public EspnMatchDataProvider(HttpClient? http = null)
    {
        _http = http ?? CreateClient();
    }

    public async Task<IReadOnlyList<Match>> GetMatchesAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var dates = from == to ? $"{from:yyyyMMdd}" : $"{from:yyyyMMdd}-{to:yyyyMMdd}";
        var url = $"{SiteBase}/scoreboard?dates={dates}&limit=200";

        using var response = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);

        var dto = await JsonSerializer.DeserializeAsync(stream, EspnJsonContext.Default.EspnScoreboardResponse, ct).ConfigureAwait(false);
        return EspnMapper.ToMatches(dto);
    }

    public async Task<IReadOnlyList<StandingRow>> GetStandingsAsync(CancellationToken ct = default)
    {
        // Standings live under /apis/v2/, not /apis/site/v2/.
        using var response = await _http.GetAsync($"{V2Base}/standings", HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);

        var dto = await JsonSerializer.DeserializeAsync(stream, EspnJsonContext.Default.EspnStandingsResponse, ct).ConfigureAwait(false);
        return EspnMapper.ToStandings(dto);
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("PLcommandpalette", "0.1"));
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return client;
    }
}
