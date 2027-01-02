using Biergarten.Pipeline.Domain.Models.Breweries;

namespace Biergarten.Pipeline.Orchestration.Stages;

/// <summary>The breweries that the brewery stage exported, and the counts of the stage.</summary>
public sealed record BreweryStageResult(
    IReadOnlyList<ExportedBrewery> Breweries,
    BatchCounts Counts
);
