using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Generic;


namespace PLcommandpalette.Data.Espn;

internal sealed class EspnScoreboardResponse
{
    public List<EspnEvent>? Events { get; set; }
}

internal sealed class EspnEvent
{
    public string? Id { get; set; }
    public string? Date { get; set; }
    public string? Name { get; set; }
    public EspnStatus? Status { get; set; }
    public List<EspnCompetition>? Competitions { get; set; }
    public List<EspnLink>? Links { get; set; }
}

internal sealed class EspnCompetition
{
    public string? Id { get; set; }
    public EspnVenue? Venue { get; set; }
    public EspnStatus? Status { get; set; }
    public List<EspnCompetitor>? Competitors { get; set; }
}

internal sealed class EspnCompetitor
{
    public string? Id { get; set; }
    public string? HomeAway { get; set; }
    public JsonElement Score { get; set; }
    public EspnTeam? Team { get; set; }
}

internal sealed class EspnTeam
{
    public string? Id { get; set; }
    public string? DisplayName { get; set; }
    public string? ShortDisplayName { get; set; }
    public string? Abbreviation { get; set; }
    public string? Logo { get; set; }
    public List<EspnLogo>? Logos { get; set; }
    public List<EspnLink>? Links { get; set; }
}

internal sealed class EspnLogo
{
    public string? Href { get; set; }
}

internal sealed class EspnLink
{
    public string? Href { get; set; }
    public List<string>? Rel { get; set; }
}

internal sealed class EspnVenue
{
    public string? FullName { get; set; }
}

internal sealed class EspnStatus
{
    public string? DisplayClock { get; set; }
    public EspnStatusType? Type { get; set; }
}

internal sealed class EspnStatusType
{
    public string? Name { get; set; }
    public string? State { get; set; }
    public string? Detail { get; set; }
    public string? ShortDetail { get; set; }
}

internal sealed class EspnStandingsResponse
{
    public List<EspnStandingsGroup>? Children { get; set; }
    public EspnStandingsBlock? Standings { get; set; }
}

internal sealed class EspnStandingsGroup
{
    public string? Name { get; set; }
    public EspnStandingsBlock? Standings { get; set; }
}

internal sealed class EspnStandingsBlock
{
    public List<EspnStandingsEntry>? Entries { get; set; }
}

internal sealed class EspnStandingsEntry
{
    public EspnTeam? Team { get; set; }
    public List<EspnStat>? Stats { get; set; }
}

internal sealed class EspnStat
{
    public string? Name { get; set; }
    public JsonElement Value { get; set; }
}
