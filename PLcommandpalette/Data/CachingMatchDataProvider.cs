using PLcommandpalette.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PLcommandpalette.Data;

public sealed class CachingMatchDataProvider : IMatchDataProvider
{
    private readonly IMatchDataProvider _inner;
    private readonly TimeSpan _matchesTtl;
    private readonly TimeSpan _standingsTtl;
    private readonly object _gate = new();
    private readonly Dictionary<(DateOnly From, DateOnly To), (DateTimeOffset At, IReadOnlyList<Match> Data)> _matches = new();
    private (DateTimeOffset At, IReadOnlyList<StandingRow> Data)? _standings;

    public CachingMatchDataProvider(IMatchDataProvider inner, TimeSpan matchesTtl, TimeSpan standingsTtl)
    {
        _inner = inner;
        _matchesTtl = matchesTtl;
        _standingsTtl = standingsTtl;
    }

    public async Task<IReadOnlyList<Match>> GetMatchesAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var key = (from, to);
        lock (_gate)
        {
            if (_matches.TryGetValue(key, out var hit) && DateTimeOffset.UtcNow - hit.At < _matchesTtl)
            {
                return hit.Data;
            }
        }

        var data = await _inner.GetMatchesAsync(from, to, ct).ConfigureAwait(false);

        lock (_gate)
        {
            if (_matches.Count > 8)
            {
                _matches.Clear();
            }

            _matches[key] = (DateTimeOffset.UtcNow, data);
        }

        return data;
    }

    public async Task<IReadOnlyList<StandingRow>> GetStandingsAsync(CancellationToken ct = default)
    {
        lock (_gate)
        {
            if (_standings is { } hit && DateTimeOffset.UtcNow - hit.At < _standingsTtl)
            {
                return hit.Data;
            }
        }

        var data = await _inner.GetStandingsAsync(ct).ConfigureAwait(false);

        lock (_gate)
        {
            _standings = (DateTimeOffset.UtcNow, data);
        }

        return data;
    }
}

