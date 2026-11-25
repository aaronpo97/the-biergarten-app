using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>Loads hand-curated reference data (cities, personas, names, beer styles) that seeds generation.</summary>
/// <remarks>Implementations are expected to cache results after the first load of each kind.</remarks>
public interface ICuratedDataService
{
    IReadOnlyList<City> LoadCities();
    IReadOnlyList<UserPersona> LoadPersonas();

    /// <returns>Forename entries keyed by ISO 3166-1 alpha-2 country code.</returns>
    IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>> LoadForenamesByCountry();

    /// <returns>Surnames keyed by ISO 3166-1 alpha-2 country code.</returns>
    IReadOnlyDictionary<string, IReadOnlyList<string>> LoadSurnamesByCountry();

    IReadOnlyList<BeerStyle> LoadBeerStyles();
}
