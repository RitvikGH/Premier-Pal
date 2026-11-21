namespace PLcommandpalette.Models;

public sealed record Team(
    string Id,
    string Name,
    string ShortName,
    string Abbreviation,
    string? LogoUrl = null,
    string? Url = null);

