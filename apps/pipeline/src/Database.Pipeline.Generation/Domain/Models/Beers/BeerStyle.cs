namespace Biergarten.Pipeline.Domain.Models.Beers;

/// <summary>A beer style loaded from curated reference data, used to seed generated beers.</summary>
/// <param name="WikipediaLink"><see langword="null" /> when curated data has no article for the style.</param>
/// <param name="MinAbv">Lower bound of alcohol by volume, as a percentage. <see langword="null" /> when unbounded.</param>
/// <param name="MaxAbv">Upper bound of alcohol by volume, as a percentage. <see langword="null" /> when unbounded.</param>
/// <param name="MinIbu">Lower bound of International Bitterness Units. <see langword="null" /> when unbounded.</param>
/// <param name="MaxIbu">Upper bound of International Bitterness Units. <see langword="null" /> when unbounded.</param>
public sealed record BeerStyle(
    string StyleName,
    string Description,
    string? WikipediaLink,
    decimal? MinAbv,
    decimal? MaxAbv,
    int? MinIbu,
    int? MaxIbu
);
