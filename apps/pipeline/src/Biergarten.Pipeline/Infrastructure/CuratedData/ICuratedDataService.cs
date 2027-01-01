using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>
///     Loads the curated reference data for the generation: cities, personas, names and beer
///     styles.
/// </summary>
/// <remarks>Each implementation must cache a result after the first load.</remarks>
public interface ICuratedDataService
{
    IReadOnlyList<City> LoadCities();
    IReadOnlyList<UserPersona> LoadPersonas();

    /// <returns>The forenames for each ISO 3166-1 alpha-2 country code.</returns>
    IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>> LoadForenamesByCountry();

    /// <returns>The surnames for each ISO 3166-1 alpha-2 country code.</returns>
    IReadOnlyDictionary<string, IReadOnlyList<string>> LoadSurnamesByCountry();

    IReadOnlyList<BeerStyle> LoadBeerStyles();
}
