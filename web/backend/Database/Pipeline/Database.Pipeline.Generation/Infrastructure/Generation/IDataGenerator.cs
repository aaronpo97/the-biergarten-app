using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Generation;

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
