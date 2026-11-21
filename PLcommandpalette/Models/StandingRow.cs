namespace PLcommandpalette.Models;

public sealed record StandingRow(
    int Position,
    Team Team,
    int Played,
    int Won,
    int Drawn,
    int Lost,
    int GoalsFor,
    int GoalsAgainst,
    int GoalDifference,
    int Points);

