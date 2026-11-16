namespace Biergarten.Pipeline.Orchestration;

public sealed record PipelineResult(
    int CitiesSampled,
    int CitiesEnriched,
    int BreweriesGenerated,
    int UsersGenerated,
    int Skipped
);
