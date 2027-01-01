namespace Biergarten.Pipeline.Infrastructure.Options;

/// <summary>The settings of a pipeline run that do not depend on the generator.</summary>
/// <param name="LocationCount">The number of cities in the sample of this run.</param>
/// <param name="Seed">
///     The seed for the random choices of the run. The value <see langword="null" /> gives a
///     different result for each run.
/// </param>
/// <param name="Truncate">
///     If the value is <see langword="true" />, the run deletes the generated data and city
///     reference data before it starts.
/// </param>
/// <param name="SkipAvatarUpload">
///     If the value is <see langword="true" />, the run does not upload the avatar images.
/// </param>
/// <param name="BeersPerBrewery">
///     The number of beers for each exported brewery. Each beer has a different style.
/// </param>
public sealed record PipelineOptions(
    string PromptDirectory,
    int LocationCount,
    int? Seed,
    bool Truncate,
    bool SkipAvatarUpload = false,
    int BeersPerBrewery = PipelineOptions.DefaultBeersPerBrewery
)
{
    /// <summary>
    ///     The number of beers for each brewery when the command line does not set one.
    /// </summary>
    public const int DefaultBeersPerBrewery = 3;
}
