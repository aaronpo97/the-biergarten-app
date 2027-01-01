namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>
///     A curated city with the text of its sources, which is the context for the model.
/// </summary>
/// <param name="Context">
///     One extract for each entry in <see cref="City.Sources" />, in the same order.
/// </param>
public sealed record EnrichedCity(City City, IReadOnlyList<SourceExtract> Context);

/// <summary>The plain text of one cited source revision.</summary>
public sealed record SourceExtract(Citation Source, string Text);
