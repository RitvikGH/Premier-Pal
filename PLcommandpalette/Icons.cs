using Microsoft.CommandPalette.Extensions.Toolkit;

namespace PLcommandpalette;

/// <summary>
/// One place for every icon the extension uses.
/// Right now all three point at the scaffold's placeholder so nothing is blank.
/// When you add your images to /Assets, change ONLY the paths below, e.g.
///   PremierLeague     -> "Assets\\PremierLeague.png"
///   PremierLeagueIdle -> "Assets\\PremierLeagueGrey.png"   (shown on the dock when nothing is live)
/// </summary>
internal static class Icons
{
    public static readonly IconInfo PremierLeague = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");

    /// <summary>Dock button for a match that is currently live.</summary>
    public static readonly IconInfo PremierLeagueLive = IconHelpers.FromRelativePath("Assets\\PremierLeague.png");

    /// <summary>Dock button when no match is live (greyed-out league logo).</summary>
    public static readonly IconInfo PremierLeagueIdle = IconHelpers.FromRelativePath("Assets\\PremierLeagueGrey.png");
}
