using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using PLcommandpalette.Services;
using System.Collections.Generic;
using System.Linq;

namespace PLcommandpalette.Pages;

internal sealed partial class LiveDockPage : ListPage
{
    private readonly LiveScoreService _live;
    private readonly ICommand _openCommand;
    private readonly ListItem _idle;

    #pragma warning disable IDE0028
    private readonly Dictionary<string, ListItem> _byMatch = new();

    #pragma warning disable IDE0330
    private readonly object _gate = new();
    private IListItem[] _current;

    public LiveDockPage(LiveScoreService live, ICommand openCommand)
    {
        _live = live;
        _openCommand = openCommand;

        Id = Ids.DockLivePage;
        Title = "Premier League Live";
        Name = "Open";
        Icon = Icons.PremierLeagueIdle;

        _idle = new ListItem(openCommand)
        {
            Title = "Premier League",
            Subtitle = "No live matches",
            Icon = Icons.PremierLeagueIdle,
        };
        _current = [_idle];

        _live.Changed += (_, _) => Refresh(raise: true);
        Refresh(raise: false);
        _live.Start();
    }

    public override IListItem[] GetItems()
    {
        lock (_gate)
        {
            return _current;
        }
    }

    private void Refresh(bool raise)
    {
        int count;
        lock (_gate)
        {
            var matches = _live.LiveMatches;
            if (matches.Count == 0)
            {
                _byMatch.Clear();
                _current = [_idle];
            }
            else
            {
                var next = new List<IListItem>(matches.Count);
                var seen = new HashSet<string>();
                foreach (var m in matches)
                {
                    if (!_byMatch.TryGetValue(m.Id, out var item))
                    {
                        item = new ListItem(_openCommand) { Icon = Icons.PremierLeagueLive };
                        _byMatch[m.Id] = item;
                    }

                    item.Title = MatchFormatter.Compact(m);
                    item.Subtitle = MatchFormatter.StatusText(m);
                    next.Add(item);
                    seen.Add(m.Id);
                }

                foreach (var stale in _byMatch.Keys.Where(k => !seen.Contains(k)).ToList())
                {
                    _byMatch.Remove(stale);
                }
                #pragma warning disable IDE0305
                _current = next.ToArray();
            }

            count = _current.Length;
        }

        if (raise)
        {
            RaiseItemsChanged(count);
        }
    }
}
