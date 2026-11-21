using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;
using PLcommandpalette.Data;
using PLcommandpalette.Data.Espn;
using PLcommandpalette.Pages;
using PLcommandpalette.Services;

namespace PLcommandpalette;

public partial class PLcommandpaletteCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;
    private readonly ICommandItem _dockBand;

    public PLcommandpaletteCommandsProvider()
    {
        DisplayName = "Premier League";
        Id = Ids.Provider;
        Icon = Icons.PremierLeague;

        // >>> The ONLY line that names a concrete data provider. Swap it to change sources. <<<
        IMatchDataProvider source = new EspnMatchDataProvider();

        // Pages share a cached view; the live poller talks to the source directly so it's always fresh.
        IMatchDataProvider cached = new CachingMatchDataProvider(source, TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(5));

        var matchesPage = new MatchesPage(cached);
        var standingsPage = new StandingsPage(cached);

        var liveService = new LiveScoreService(source);
        var livePage = new LiveDockPage(liveService, matchesPage);

        _commands =
        [
            new CommandItem(matchesPage)
            {
                Title = "Premier League Matches",
                Subtitle = "Live scores, results and fixtures",
            },
            new CommandItem(standingsPage)
            {
                Title = "Premier League Table",
                Subtitle = "Current standings",
            },
        ];

        _dockBand = new CommandItem(livePage) { Title = "Premier League Live" };
    }

    public override ICommandItem[] TopLevelCommands() => _commands;

    public override ICommandItem[]? GetDockBands() => [_dockBand];
}
