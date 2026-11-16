using Biergarten.Pipeline.Models.Beers;
using Biergarten.Pipeline.Models.Cities;
using Biergarten.Pipeline.Models.Users;

namespace Biergarten.Pipeline.CuratedData;

public interface ICuratedDataService
{
    IReadOnlyList<City> LoadCities();
    IReadOnlyList<UserPersona> LoadPersonas();
    IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>> LoadForenamesByCountry();
    IReadOnlyDictionary<string, IReadOnlyList<string>> LoadSurnamesByCountry();
    IReadOnlyList<BeerStyle> LoadBeerStyles();
}
