namespace Biergarten.Pipeline.Domain.Models.Beers;

/// <summary>A beer style from the curated reference data.</summary>
/// <param name="WikipediaLink">
///     The value is <see langword="null" /> when the curated data has no article for the style.
/// </param>
/// <param name="MinAbv">
///     The minimum alcohol by volume, as a percentage. The value <see langword="null" /> means no
///     limit.
/// </param>
/// <param name="MaxAbv">
///     The maximum alcohol by volume, as a percentage. The value <see langword="null" /> means no
///     limit.
/// </param>
/// <param name="MinIbu">
///     The minimum International Bitterness Units. The value <see langword="null" /> means no
///     limit.
/// </param>
/// <param name="MaxIbu">
///     The maximum International Bitterness Units. The value <see langword="null" /> means no
///     limit.
/// </param>
public sealed record BeerStyle(
    string StyleName,
    string Description,
    string? WikipediaLink,
    decimal? MinAbv,
    decimal? MaxAbv,
    int? MinIbu,
    int? MaxIbu
);
