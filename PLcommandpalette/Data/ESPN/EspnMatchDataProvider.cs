using PLcommandpalette.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;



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
        if (to < from)
        {
            (from, to) = (to, from);
        }

        // ESPN rejects date ranges (HTTP 400). It accepts ONE day (YYYYMMDD) or ONE month (YYYYMM),
        // so a range is fetched as several requests and merged.
        var responses = await Task.WhenAll(DateKeys(from, to).Select(key => FetchScoreboardAsync(key, ct))).ConfigureAwait(false);

        var byId = new Dictionary<string, Match>();
        foreach (var response in responses)
        {
            foreach (var match in EspnMapper.ToMatches(response))
            {
                byId[match.Id] = match;
            }
        }

        // Month requests return the whole month, so trim to the requested window (UTC kickoff dates).
        return byId.Values
            .Where(m =>
            {
                var day = DateOnly.FromDateTime(m.KickoffUtc.UtcDateTime);
                return day >= from && day <= to;
            })
            .OrderBy(m => m.KickoffUtc)
            .ToList();
    }

    private async Task<EspnScoreboardResponse?> FetchScoreboardAsync(string dates, CancellationToken ct)
    {
        var url = $"{SiteBase}/scoreboard?dates={dates}";
        using var response = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        return await JsonSerializer.DeserializeAsync(stream, EspnJsonContext.Default.EspnScoreboardResponse, ct).ConfigureAwait(false);
    }

    /// <summary>Short ranges become one request per day; longer ones one request per month.</summary>
    private static List<string> DateKeys(DateOnly from, DateOnly to)
    {
        var keys = new List<string>();
        if (to.DayNumber - from.DayNumber <= 2)
        {
            for (var d = from; d <= to; d = d.AddDays(1))
            {
                keys.Add(d.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            }
        }
        else
        {
            for (var m = new DateOnly(from.Year, from.Month, 1); m <= to; m = m.AddMonths(1))
            {
                keys.Add(m.ToString("yyyyMM", CultureInfo.InvariantCulture));
            }
        }

        return keys;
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
