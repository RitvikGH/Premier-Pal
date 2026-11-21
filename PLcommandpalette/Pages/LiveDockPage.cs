using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using PLcommandpalette.Services;

namespace PLcommandpalette.Pages;

/// <summary>
/// Backs the dock band. Each live match is one dock button ("ARS 2-1 CHE" / "67'").
/// With no live match it shows a single idle "Premier League" button (greyed-out icon).
/// Existing buttons are updated in place, so scores change without the band being rebuilt.
/// </summary>
internal sealed partial class LiveDockPage : ListPage
{
    private readonly LiveScoreService _live;
    private readonly ICommand _openCommand;
    private readonly ListItem _idle;
    private readonly Dictionary<string, ListItem> _byMatch = new();
    private readonly object _gate = new();
    private IListItem[] _current;

    public LiveDockPage(LiveScoreService live, ICommand openCommand)
    {
        _live = live;
        _openCommand = openCommand;

        Id = Ids.DockLivePage;
        Title = "Premier League Live";
        Name = "Open";
        Icon = Icons.PremierLeague;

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
