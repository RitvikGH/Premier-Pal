using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using PLcommandpalette.Data;
using PLcommandpalette.Models;
using PLcommandpalette.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;


namespace PLcommandpalette.Pages;

/// <summary>Live scores, recent results and the coming week's fixtures, grouped into sections.</summary>
internal sealed partial class MatchesPage : AsyncListPage
{
    private readonly IMatchDataProvider _data;

    public MatchesPage(IMatchDataProvider data)
        : base(TimeSpan.FromSeconds(30), "No matches found", "No Premier League matches in the next week.")
    {
        _data = data;
        Id = Ids.MatchesPage;
        Icon = Icons.PremierLeague;
        Title = "Premier League Matches";
        Name = "Open";
    }

    protected override async Task<IListItem[]> LoadItemsAsync(CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var matches = await _data.GetMatchesAsync(today.AddDays(-1), today.AddDays(7), ct).ConfigureAwait(false);

        var now = DateTime.Now;
        return matches
            .OrderBy(m => m.IsLive ? 0 : 1)
            .ThenBy(m => m.KickoffUtc)
            .Select(m => ToItem(m, now))
#pragma warning disable IDE0305
            .ToArray();
    }

    private static IListItem ToItem(Match m, DateTime nowLocal)
    {
        ICommand command = m.Url is { Length: > 0 } url
            ? new OpenUrlCommand(url) { Name = "Open on ESPN" }
            : new NoOpCommand();

        var item = new ListItem(command)
        {
            Title = MatchFormatter.Title(m),
            Subtitle = MatchFormatter.Subtitle(m),
            Icon = m.Home.LogoUrl is { Length: > 0 } logo ? new IconInfo(logo) : Icons.PremierLeague,
            Section = MatchFormatter.Section(m, nowLocal),
        };

        if (m.IsLive)
        {
            item.Tags = [new Tag { Text = "LIVE" }];
        }

        return item;
    }
}
