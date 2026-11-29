namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>A curated city used as the anchor location for generated breweries and users.</summary>
/// <param name="Iso31662">ISO 3166-2 subdivision code for <paramref name="StateProvince" />.</param>
/// <param name="Iso31661">ISO 3166-1 alpha-2 country code for <paramref name="Country" />, used to key forename/surname lookups.</param>
/// <param name="LocalLanguages">Languages used when generating local-language content for this city.</param>
/// <param name="Sources">
///     Wikipedia revisions fetched as RAG context, in order: the city article, then regional,
///     country and continental beer articles, then local-language articles. Each has a
///     <see cref="Citation.Revision" />.
/// </param>
/// <param name="LocationSources">
///     Provenance citations for the coordinates, region and Wikipedia link resolution, kept for
///     export and audit; generation does not read them.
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
