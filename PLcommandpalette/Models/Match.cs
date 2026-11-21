using System;
namespace PLcommandpalette.Models;

public sealed record Match(
    string Id,
    Team Home,
    Team Away,
    int? HomeScore,
    int? AwayScore,
    DateTimeOffset KickoffUtc,
    MatchStatus Status,
    string? Minute = null,
    string? Venue = null,
    string? Url = null)
{
    public bool IsLive => Status is MatchStatus.Live or MatchStatus.HalfTime;

    public bool HasScore => HomeScore.HasValue && AwayScore.HasValue;
}
