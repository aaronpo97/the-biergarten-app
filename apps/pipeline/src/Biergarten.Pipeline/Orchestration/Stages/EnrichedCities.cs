using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Orchestration.Stages;

/// <summary>The cities that have source context, and the number of cities that the run skipped.</summary>
public sealed record EnrichedCities(IReadOnlyList<EnrichedCity> Cities, int Skipped);
