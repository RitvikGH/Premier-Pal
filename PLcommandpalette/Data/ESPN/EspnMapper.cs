using System.Globalization;
using System.Text.Json;
using PLcommandpalette.Models;
using System;
using System.Collections.Generic;
using System.Linq;


namespace PLcommandpalette.Data.Espn;


internal static class EspnMapper
{
    public static IReadOnlyList<Match> ToMatches(EspnScoreboardResponse? response)
    {
        var result = new List<Match>();
        foreach (var e in response?.Events ?? [])
        {
            if (ToMatch(e) is { } match)
            {
                result.Add(match);
            }
        }

        return result;
    }

    public static IReadOnlyList<StandingRow> ToStandings(EspnStandingsResponse? response)
    {
        var entries = response?.Children?.FirstOrDefault()?.Standings?.Entries
                      ?? response?.Standings?.Entries
                      ?? [];

        var rows = new List<StandingRow>();
        var index = 0;
        foreach (var entry in entries)
        {
            index++;
            if (entry.Team is null)
            {
                continue;
            }

            var stats = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
            foreach (var s in entry.Stats ?? [])
            {
                if (s.Name is { Length: > 0 } name)
                {
                    stats[name] = s.Value;
                }
            }

            int Stat(string name) => stats.TryGetValue(name, out var v) ? ToInt(v) ?? 0 : 0;

            var position = stats.TryGetValue("rank", out var rank) && ToInt(rank) is { } r && r > 0 ? r : index;

            rows.Add(new StandingRow(
                Position: position,
                Team: ToTeam(entry.Team),
                Played: Stat("gamesPlayed"),
                Won: Stat("wins"),
                Drawn: Stat("ties"),
                Lost: Stat("losses"),
                GoalsFor: Stat("pointsFor"),
                GoalsAgainst: Stat("pointsAgainst"),
                GoalDifference: Stat("pointDifferential"),
                Points: Stat("points")));
        }

        return rows.OrderBy(r => r.Position).ToList();
    }

    private static Match? ToMatch(EspnEvent e)
    {
        var comp = e.Competitions?.FirstOrDefault();
        var home = comp?.Competitors?.FirstOrDefault(c => string.Equals(c.HomeAway, "home", StringComparison.OrdinalIgnoreCase));
        var away = comp?.Competitors?.FirstOrDefault(c => string.Equals(c.HomeAway, "away", StringComparison.OrdinalIgnoreCase));
        if (comp is null || home?.Team is null || away?.Team is null || e.Id is null)
        {
            return null;
        }

        if (!DateTimeOffset.TryParse(e.Date, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var kickoff))
        {
            return null;
        }

        var status = e.Status ?? comp.Status;
        var matchStatus = MapStatus(status);

        int? homeScore = null;
        int? awayScore = null;
        if (matchStatus is not (MatchStatus.Scheduled or MatchStatus.Postponed))
        {
            homeScore = ToInt(home.Score);
            awayScore = ToInt(away.Score);
        }

        var minute = matchStatus switch
        {
            MatchStatus.Live => Clean(status?.DisplayClock) ?? Clean(status?.Type?.ShortDetail) ?? "Live",
            MatchStatus.HalfTime => "HT",
            MatchStatus.FullTime => "FT",
            _ => null,
        };

        return new Match(
            Id: e.Id,
            Home: ToTeam(home.Team),
            Away: ToTeam(away.Team),
            HomeScore: homeScore,
            AwayScore: awayScore,
            KickoffUtc: kickoff.ToUniversalTime(),
            Status: matchStatus,
            Minute: minute,
            Venue: Clean(comp.Venue?.FullName),
            Url: PickLink(e.Links, "summary", "gamecast", "desktop"));
    }

    private static MatchStatus MapStatus(EspnStatus? status)
    {
        var name = status?.Type?.Name?.ToUpperInvariant() ?? string.Empty;
        var state = status?.Type?.State?.ToLowerInvariant() ?? string.Empty;

        if (name.Contains("POSTPONED", StringComparison.Ordinal))
        {
            return MatchStatus.Postponed;
        }

        if (name.Contains("CANCEL", StringComparison.Ordinal)
            || name.Contains("ABANDON", StringComparison.Ordinal)
            || name.Contains("SUSPEND", StringComparison.Ordinal)
            || name.Contains("DELAY", StringComparison.Ordinal)
            || name.Contains("FORFEIT", StringComparison.Ordinal))
        {
            return MatchStatus.Other;
        }

        if (name.Contains("HALFTIME", StringComparison.Ordinal) || name.Contains("HALF_TIME", StringComparison.Ordinal))
        {
            return MatchStatus.HalfTime;
        }

        return state switch
        {
            "in" => MatchStatus.Live,
            "post" => MatchStatus.FullTime,
            "pre" => MatchStatus.Scheduled,
            _ => MatchStatus.Other,
        };
    }

    private static Team ToTeam(EspnTeam t)
    {
        var name = Clean(t.DisplayName) ?? Clean(t.ShortDisplayName) ?? "Unknown";
        var abbr = Clean(t.Abbreviation) ?? name[..Math.Min(3, name.Length)].ToUpperInvariant();
        return new Team(
            Id: t.Id ?? name,
            Name: name,
            ShortName: Clean(t.ShortDisplayName) ?? name,
            Abbreviation: abbr,
            LogoUrl: Clean(t.Logo) ?? Clean(t.Logos?.FirstOrDefault()?.Href),
            Url: PickLink(t.Links, "clubhouse"));
    }

    private static string? PickLink(List<EspnLink>? links, params string[] preferredRels)
    {
        if (links is null || links.Count == 0)
        {
            return null;
        }

        foreach (var rel in preferredRels)
        {
            var hit = links.FirstOrDefault(l => l.Rel?.Contains(rel, StringComparer.OrdinalIgnoreCase) == true);
            if (Clean(hit?.Href) is { } href)
            {
                return href;
            }
        }

        return Clean(links[0].Href);
    }

    private static int? ToInt(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Number when e.TryGetInt32(out var i) => i,
        JsonValueKind.Number when e.TryGetDouble(out var d) => (int)Math.Round(d),
        JsonValueKind.String when int.TryParse(e.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) => i,
        JsonValueKind.Object when e.TryGetProperty("value", out var v) => ToInt(v),
        JsonValueKind.Object when e.TryGetProperty("displayValue", out var dv) => ToInt(dv),
        _ => null,
    };

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
