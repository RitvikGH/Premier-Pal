using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using PLcommandpalette.Data;
using PLcommandpalette.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;


namespace PLcommandpalette.Pages;

internal sealed partial class StandingsPage : AsyncListPage
{
    private readonly IMatchDataProvider _data;

    public StandingsPage(IMatchDataProvider data)
        : base(TimeSpan.FromMinutes(5), "No table available", "The league table couldn't be found.")
    {
        _data = data;
        Id = Ids.StandingsPage;
        Icon = Icons.PremierLeague;
        Title = "Premier League Table";
        Name = "Open";
    }

    protected override async Task<IListItem[]> LoadItemsAsync(CancellationToken ct)
    {
        var rows = await _data.GetStandingsAsync(ct).ConfigureAwait(false);
    #pragma warning disable IDE0305
        return rows.Select(ToItem).ToArray();
    #pragma warning restore IDE0305
    }

    private static IListItem ToItem(StandingRow r)
    {
        ICommand command = r.Team.Url is { Length: > 0 } url
            ? new OpenUrlCommand(url) { Name = "Open team page" }
            : new NoOpCommand();

        return new ListItem(command)
        {
            Title = $"{r.Position}. {r.Team.Name}",
            Subtitle = $"P{r.Played}  W{r.Won}  D{r.Drawn}  L{r.Lost}  GD {r.GoalDifference:+#;-#;0}",
            Icon = r.Team.LogoUrl is { Length: > 0 } logo ? new IconInfo(logo) : Icons.PremierLeague,
            Tags = [new Tag { Text = $"{r.Points} pts" }],
        };
    }
}
