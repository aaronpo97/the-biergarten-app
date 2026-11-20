using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.CuratedData;

public interface ICuratedDataService
{
    IReadOnlyList<City> LoadCities();
    IReadOnlyList<UserPersona> LoadPersonas();
    IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>> LoadForenamesByCountry();
    IReadOnlyDictionary<string, IReadOnlyList<string>> LoadSurnamesByCountry();
    IReadOnlyList<BeerStyle> LoadBeerStyles();
}
