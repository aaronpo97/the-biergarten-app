namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>A curated city that supplies the location of generated breweries and users.</summary>
/// <param name="Iso31662">The ISO 3166-2 code of <paramref name="StateProvince" />.</param>
/// <param name="Iso31661">
///     The ISO 3166-1 alpha-2 code of <paramref name="Country" />. The code is the key for
///     forenames and surnames.
/// </param>
/// <param name="LocalLanguages">The languages for the local-language content of this city.</param>
/// <param name="Sources">
///     The Wikipedia revisions that supply context to the model. The order is the city article,
///     then regional, country and continental beer articles, then local-language articles. Each one
///     has a <see cref="Citation.Revision" />.
/// </param>
/// <param name="LocationSources">
///     The citations for the coordinates, the region and the Wikipedia link. The export and audits
///     use them. The generation does not read them.
/// </param>
public sealed record City(
    string CityName,
    string StateProvince,
    string Iso31662,
    string Country,
    string Iso31661,
    double Longitude,
    double Latitude,
    IReadOnlyList<string> LocalLanguages,
    PostalCodeSpec PostalCode,
    IReadOnlyList<Citation> Sources,
    IReadOnlyList<Citation> LocationSources
);
