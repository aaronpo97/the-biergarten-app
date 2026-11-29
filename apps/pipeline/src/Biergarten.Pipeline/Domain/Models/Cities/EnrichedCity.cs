namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>A curated city paired with the text of its sources, used as LLM context when generating content for it.</summary>
/// <param name="Context">One extract per entry in <see cref="City.Sources" />, in the same order.</param>
public sealed record EnrichedCity(City City, IReadOnlyList<SourceExtract> Context);

/// <summary>The plain text of one cited source revision.</summary>
public sealed record SourceExtract(Citation Source, string Text);
