using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace PLcommandpalette.Pages;

/// <summary>
/// ListPage that loads its items asynchronously: shows a loading state, refreshes when stale,
/// and shows a friendly message instead of crashing when the feed is unavailable.
/// </summary>
internal abstract partial class AsyncListPage : ListPage
{
    private readonly TimeSpan _staleAfter;
    private IListItem[] _items = [];
    private DateTimeOffset _loadedAt = DateTimeOffset.MinValue;
    private int _loading;

    protected AsyncListPage(TimeSpan staleAfter, string emptyTitle, string emptySubtitle)
    {
        _staleAfter = staleAfter;
        SetEmpty(emptyTitle, emptySubtitle);
    }

    protected abstract Task<IListItem[]> LoadItemsAsync(CancellationToken ct);

    public override IListItem[] GetItems()
    {
        if (DateTimeOffset.UtcNow - _loadedAt > _staleAfter)
        {
            StartRefresh();
        }

        return _items;
    }

    protected void SetEmpty(string title, string subtitle)
    {
        EmptyContent = new CommandItem
        {
            Title = title,
            Subtitle = subtitle,
            Icon = Icons.PremierLeague,
        };
    }

    private void StartRefresh()
    {
        if (Interlocked.Exchange(ref _loading, 1) == 1)
        {
            return;
        }

        IsLoading = true;
        _ = Task.Run(async () =>
        {
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                _items = await LoadItemsAsync(cts.Token).ConfigureAwait(false);
                _loadedAt = DateTimeOffset.UtcNow;
            }
            catch (Exception)
            {
                _items = [];
                SetEmpty("Couldn't load data", "Check your connection and reopen this page.");

                // Allow a retry shortly, but don't loop.
                _loadedAt = DateTimeOffset.UtcNow - _staleAfter + TimeSpan.FromSeconds(10);
            }
            finally
            {
                IsLoading = false;
                Interlocked.Exchange(ref _loading, 0);
                RaiseItemsChanged(_items.Length);
            }
        });
    }
}
