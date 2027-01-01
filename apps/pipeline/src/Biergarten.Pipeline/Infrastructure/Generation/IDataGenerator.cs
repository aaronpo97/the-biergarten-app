using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Generates brewery, user and beer content.</summary>
/// <remarks>
///     The model name and the prompts are public, so that the export can record the origin of each
///     record.
/// </remarks>
public interface IDataGenerator
{
    /// <summary>Gets the model name that each generation batch records.</summary>
    string ModelName { get; }

    /// <summary>
    ///     Gets the system prompt of every brewery call, or <see langword="null" /> when the
    ///     generator uses no prompt.
    /// </summary>
    string? BrewerySystemPrompt { get; }

    /// <summary>
    ///     Gets the system prompt of every user call, or <see langword="null" /> when the generator
    ///     uses no prompt.
    /// </summary>
    string? UserSystemPrompt { get; }

    /// <summary>
    ///     Gets the system prompt of every beer call, or <see langword="null" /> when the generator
    ///     uses no prompt.
    /// </summary>
    string? BeerSystemPrompt { get; }

    /// <summary>Prepares a beer for an exported brewery.</summary>
    /// <remarks>The ABV and IBU are in the ranges of <paramref name="style" />.</remarks>
    /// <param name="usedNames">
    ///     The names of the other beers of the brewery. A generator with a model rejects a reply
    ///     that uses one of them.
    /// </param>
    GenerationCall<GeneratedBeer> PrepareBeer(
        ExportedBrewery brewery,
        BeerStyle style,
        IReadOnlyCollection<string> usedNames
    );

    /// <summary>Prepares a brewery for a city.</summary>
    /// <remarks>A generator with a model uses the subjects in <paramref name="brief" />.</remarks>
    GenerationCall<GeneratedBrewery> PrepareBrewery(EnrichedCity city, BreweryBrief brief);

    /// <summary>Prepares a user profile for a name and a persona.</summary>
    GenerationCall<GeneratedUser> PrepareUser(City city, UserPersona persona, SampledName name);
}
