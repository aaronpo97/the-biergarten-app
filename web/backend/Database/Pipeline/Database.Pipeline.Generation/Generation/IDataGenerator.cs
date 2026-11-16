using Biergarten.Pipeline.Models.Breweries;
using Biergarten.Pipeline.Models.Cities;
using Biergarten.Pipeline.Models.Users;

namespace Biergarten.Pipeline.Generation;

public interface IDataGenerator
{
    string ModelName { get; }
    string BreweryPromptVersion { get; }
    string UserPromptVersion { get; }

    Task<GeneratedBrewery> GenerateBreweryAsync(
        EnrichedCity city,
        CancellationToken cancellationToken = default
    );
    Task<GeneratedUser> GenerateUserAsync(
        EnrichedCity city,
        UserPersona persona,
        SampledName name,
        CancellationToken cancellationToken = default
    );
}
