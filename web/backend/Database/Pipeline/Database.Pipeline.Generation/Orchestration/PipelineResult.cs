namespace Biergarten.Pipeline.Orchestration;

/// <summary>Summary counts from a completed pipeline run.</summary>
/// <param name="Skipped">Cities skipped at any stage (enrichment, or user or brewery generation) due to a recoverable failure.</param>
/// <param name="BeersSkipped">Individual beers skipped due to a recoverable failure. Counts beers, not cities.</param>
public sealed record PipelineResult(
    int CitiesSampled,
    int CitiesEnriched,
    int BreweriesGenerated,
    int UsersGenerated,
    int BeersGenerated,
    int Skipped,
    int BeersSkipped
);
