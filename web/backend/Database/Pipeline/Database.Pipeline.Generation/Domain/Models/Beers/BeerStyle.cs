namespace Biergarten.Pipeline.Models.Beers;

public sealed record BeerStyle(
    string StyleName,
    string Description,
    string? WikipediaLink,
    decimal? MinAbv,
    decimal? MaxAbv,
    int? MinIbu,
    int? MaxIbu
);
