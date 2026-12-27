namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     The effect of one featured-brewery selection.
/// </summary>
public enum FeaturedBrewerySelectionOutcome
{
    /// <summary>The call featured a brewery post.</summary>
    Featured,

    /// <summary>The day has a featured brewery, which stays.</summary>
    DayAlreadyFeatured,

    /// <summary>There are no brewery posts to feature.</summary>
    NoBreweries,
}

/// <summary>
///     The result of one featured-brewery selection.
/// </summary>
/// <param name="Outcome">The effect of the call.</param>
/// <param name="BreweryPostId">
///     The ID of the post that the call featured. The value is <see langword="null" /> unless
///     <paramref name="Outcome" /> is <see cref="FeaturedBrewerySelectionOutcome.Featured" />.
/// </param>
public record FeaturedBrewerySelectionResult(
    FeaturedBrewerySelectionOutcome Outcome,
    Guid? BreweryPostId = null
)
{
    /// <summary>
    ///     Makes the result for a featured post.
    /// </summary>
    public static FeaturedBrewerySelectionResult Featured(Guid breweryPostId) =>
        new(FeaturedBrewerySelectionOutcome.Featured, breweryPostId);
}
