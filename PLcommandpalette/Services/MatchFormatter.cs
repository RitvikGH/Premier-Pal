using PLcommandpalette.Models;
using System;
using System.Globalization;

namespace PLcommandpalette.Services;

//Turns domain matches into display text. Shared by the list pages and the dock.
internal static class MatchFormatter
{
    // for example : "Arsenal 2-1 Chelsea" or "Arsenal vs Chelsea"
    public static string Title(Match m) =>
        m.HasScore ? $"{m.Home.Name} {m.HomeScore}-{m.AwayScore} {m.Away.Name}" : $"{m.Home.Name} vs {m.Away.Name}";

    //"ARS 2-1 CHE" — short for the dock button 
    public static string Compact(Match m) =>
        m.HasScore ? $"{m.Home.Abbreviation} {m.HomeScore}-{m.AwayScore} {m.Away.Abbreviation}" : $"{m.Home.Abbreviation} v {m.Away.Abbreviation}";

    public static string StatusText(Match m) => m.Status switch
    {
        MatchStatus.Live => m.Minute ?? "Live",
        MatchStatus.HalfTime => "Half-time",
        MatchStatus.FullTime => "Full time",
        MatchStatus.Postponed => "Postponed",
        MatchStatus.Scheduled => m.KickoffUtc.ToLocalTime().ToString("t", CultureInfo.CurrentCulture),
        _ => "Status unavailable",
    };

    public static string Subtitle(Match m) =>
        string.IsNullOrWhiteSpace(m.Venue) ? StatusText(m) : $"{StatusText(m)} \u00B7 {m.Venue}";

    // header texts
    public static string Section(Match m, DateTime nowLocal)
    {
        if (m.IsLive)
        {
            return "Live now";
        }

        var day = m.KickoffUtc.ToLocalTime().Date;
        var diff = (day - nowLocal.Date).Days;
        return diff switch
        {
            0 => "Today",
            1 => "Tomorrow",
            -1 => "Yesterday",
            _ => day.ToString("ddd d MMM", CultureInfo.CurrentCulture),
        };
    }
}
