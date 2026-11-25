namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>A curated city paired with a region blurb, used as LLM context when generating content for it.</summary>
/// <param name="RegionContext">Background text (for example, a Wikipedia summary) sourced via <c>IEnrichmentService</c>.</param>
public sealed record EnrichedCity(City City, string RegionContext);
