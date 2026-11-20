using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Generates brewery and user content, recording the model and prompt version used so output stays traceable.</summary>
public interface IDataGenerator
{
    /// <summary>Gets the identifier of the model backing this generator, recorded in <see cref="Biergarten.Pipeline.Domain.Models.GenerationMetadata" />.</summary>
    string ModelName { get; }

    /// <summary>Gets a short, stable identifier for the brewery prompt's current content, changing whenever the prompt text changes.</summary>
    string BreweryPromptVersion { get; }

    /// <summary>Gets a short, stable identifier for the user prompt's current content, changing whenever the prompt text changes.</summary>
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
