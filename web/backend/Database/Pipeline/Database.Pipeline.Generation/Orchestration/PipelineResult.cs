namespace Biergarten.Pipeline.Orchestration;

/// <summary>Summary counts from a completed pipeline run.</summary>
/// <param name="Skipped">Cities skipped at any stage (enrichment, or user, brewery or beer generation) due to a recoverable failure.</param>
public sealed record PipelineResult(
    int CitiesSampled,
    int CitiesEnriched,
    int BreweriesGenerated,
    int UsersGenerated,
    int BeersGenerated,
    int Skipped
);
