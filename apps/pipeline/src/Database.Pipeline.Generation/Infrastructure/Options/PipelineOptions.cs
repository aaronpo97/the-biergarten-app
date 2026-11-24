namespace Biergarten.Pipeline.Infrastructure.Options;

/// <summary>Configures a pipeline run independent of which LLM backend generates the content.</summary>
/// <param name="LocationCount">Number of cities to sample for this run.</param>
/// <param name="Seed"><see langword="null" /> for a non-deterministic run; otherwise seeds city sampling for reproducible runs.</param>
/// <param name="Truncate">When <see langword="true" />, clears previously generated and city reference data before the run starts.</param>
/// <param name="SkipAvatarUpload">When <see langword="true" />, discards generated avatar images instead of uploading them to storage.</param>
/// <param name="BeersPerBrewery">Number of beers, each in a distinct style, to generate for every exported brewery.</param>
public sealed record PipelineOptions(
    string PromptDirectory,
    int LocationCount,
    int? Seed,
    bool Truncate,
    bool SkipAvatarUpload = false,
    int BeersPerBrewery = PipelineOptions.DefaultBeersPerBrewery
)
{
    /// <summary>Beers generated per brewery when a run does not set a count. Shared by the CLI default.</summary>
    public const int DefaultBeersPerBrewery = 3;
}
