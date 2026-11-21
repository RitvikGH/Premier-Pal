using PLcommandpalette.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PLcommandpalette.Data
{
    internal interface IMatchDataProvider
    {
        Task<IReadOnlyList<Match>> GetMatchesAsync(DateOnly from, DateOnly to, CancellationToken ct = default);

        Task<IReadOnlyList<StandingRow>> GetStandingsAsync(CancellationToken ct = default);
    }
}
