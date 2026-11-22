using PLcommandpalette.Data;
using PLcommandpalette.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace PLcommandpalette.Services;

//background poller for keeping up with ESPN's API 
//Doesn't interact with ESPN directly, uses data provider interface. 

internal sealed partial class LiveScoreService : IDisposable
{
    private static readonly TimeSpan FastPoll = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan SlowPoll = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan KickoffLead = TimeSpan.FromMinutes(15);

    private readonly IMatchDataProvider _provider;
    private readonly CancellationTokenSource _cts = new();
    private int _started;
    private string _signature = string.Empty;
    private IReadOnlyList<Match> _live = [];

    public LiveScoreService(IMatchDataProvider provider)
    {
        _provider = provider;
    }

    /// <summary>Raised (on a background thread) when the set of live matches or any score/minute changes.</summary>
    public event EventHandler? Changed;

    public IReadOnlyList<Match> LiveMatches => _live;

    public void Start()
    {
        if (Interlocked.Exchange(ref _started, 1) == 1)
        {
            return;
        }

        _ = Task.Run(() => RunAsync(_cts.Token));
    }

    public void Dispose() => _cts.Cancel();

    private async Task RunAsync(CancellationToken ct)
    {
        var failures = 0;
        while (!ct.IsCancellationRequested)
        {
            TimeSpan delay;
            try
            {
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var matches = await _provider.GetMatchesAsync(today.AddDays(-1), today, ct).ConfigureAwait(false);
                failures = 0;
                Publish(matches.Where(m => m.IsLive).OrderBy(m => m.KickoffUtc).ToList());
                delay = NextDelay(matches, DateTimeOffset.UtcNow);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                return;
            }
            catch (Exception)
            {
                failures++;
                if (failures >= 3)
                {
                    // Don't show stale scores forever if the feed is down.
                    Publish([]);
                }

                delay = TimeSpan.FromSeconds(Math.Min(300, 30 * failures));
            }

            try
            {
                await Task.Delay(delay, ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private void Publish(IReadOnlyList<Match> live)
    {
        var signature = string.Join('|', live.Select(m => $"{m.Id}:{m.HomeScore}-{m.AwayScore}:{m.Minute}:{m.Status}"));
        if (signature == _signature)
        {
            return;
        }

        _signature = signature;
        _live = live;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    internal static TimeSpan NextDelay(IReadOnlyList<Match> matches, DateTimeOffset now)
    {
        if (matches.Any(m => m.IsLive))
        {
            return FastPoll;
        }

        // A match whose kickoff just passed may not have flipped to "live" on the feed yet.
        if (matches.Any(m => m.Status == MatchStatus.Scheduled
                             && m.KickoffUtc <= now
                             && now - m.KickoffUtc < TimeSpan.FromHours(3)))
        {
            return FastPoll;
        }

        var upcoming = matches
            .Where(m => m.Status == MatchStatus.Scheduled && m.KickoffUtc > now)
            .Select(m => m.KickoffUtc)
            .DefaultIfEmpty(DateTimeOffset.MaxValue)
            .Min();

        if (upcoming == DateTimeOffset.MaxValue)
        {
            return SlowPoll;
        }

        var untilWarmup = upcoming - now - KickoffLead;
        if (untilWarmup <= TimeSpan.Zero)
        {
            return FastPoll;
        }

        return untilWarmup < SlowPoll ? (untilWarmup < FastPoll ? FastPoll : untilWarmup) : SlowPoll;
    }
}

