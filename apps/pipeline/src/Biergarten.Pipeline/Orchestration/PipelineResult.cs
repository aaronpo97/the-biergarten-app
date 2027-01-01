namespace Biergarten.Pipeline.Orchestration;

/// <summary>The record counts of a completed pipeline run.</summary>
/// <param name="Skipped">
///     The number of cities that the run skipped in the enrichment, user or brewery stage.
/// </param>
/// <param name="BeersSkipped">
///     The number of beers that the run skipped. This count is not a number of cities.
/// </param>
public sealed record PipelineResult(
    int CitiesSampled,
    int CitiesEnriched,
    int BreweriesGenerated,
    int UsersGenerated,
    int BeersGenerated,
    int Skipped,
    int BeersSkipped
);
