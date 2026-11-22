using Microsoft.CommandPalette.Extensions.Toolkit;

namespace PLcommandpalette;

internal static class Icons
{
    public static readonly IconInfo PremierLeague = IconHelpers.FromRelativePath("Assets\\PremierLeague.png");

    public static readonly IconInfo PremierLeagueLive = PremierLeague;

    public static readonly IconInfo PremierLeagueIdle = IconHelpers.FromRelativePath("Assets\\PremierLeagueGrey.png");
}
