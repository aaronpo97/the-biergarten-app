using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Generates brewery, user, and beer content, and exposes the model and prompts so output stays traceable.</summary>
public interface IDataGenerator
{
    /// <summary>Gets the identifier of the model backing this generator, recorded on each generation batch.</summary>
    string ModelName { get; }

    /// <summary>Gets the system prompt of every brewery call, or <see langword="null" /> when the generator uses no prompt.</summary>
    string? BrewerySystemPrompt { get; }

    /// <summary>Gets the system prompt of every user call, or <see langword="null" /> when the generator uses no prompt.</summary>
    string? UserSystemPrompt { get; }

    /// <summary>Gets the system prompt of every beer call, or <see langword="null" /> when the generator uses no prompt.</summary>
    string? BeerSystemPrompt { get; }

    /// <summary>Prepares a beer in <paramref name="style" /> for an exported brewery, with ABV and IBU inside the style's ranges.</summary>
    /// <param name="usedNames">Names of the brewery's other beers. A model-backed generator rejects a reply that uses one of them.</param>
    GenerationCall<GeneratedBeer> PrepareBeer(
        ExportedBrewery brewery,
        BeerStyle style,
        IReadOnlyCollection<string> usedNames
    );

    /// <summary>Prepares a brewery for <paramref name="city" />. A model-backed generator uses the subjects in <paramref name="brief" />.</summary>
    GenerationCall<GeneratedBrewery> PrepareBrewery(EnrichedCity city, BreweryBrief brief);

    /// <summary>Prepares a user profile for a sampled name and persona.</summary>
    GenerationCall<GeneratedUser> PrepareUser(City city, UserPersona persona, SampledName name);
}
