using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Gets and sets the featured brewery post for each UTC day.
/// </summary>
public interface IFeaturedBreweryRepository
{
    /// <summary>
    ///     Gets the brewery post featured at a UTC instant.
    /// </summary>
    /// <remarks>
    ///     Falls back to the newest brewery when no window covers the instant or its brewery was
    ///     deleted.
    /// </remarks>
    /// <param name="requestingUserId">
    ///     The user whose active rating the method puts in <see cref="BreweryPost.YourRating" />.
    /// </param>
    /// <returns>The post, or <see langword="null" /> when no brewery posts exist.</returns>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.InvariantViolationException">
    ///     Thrown when <paramref name="instantUtc" /> is not a UTC value.
    /// </exception>
    Task<BreweryPost?> GetFeaturedAsync(
        DateTime instantUtc,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Selects a random brewery post as the feature for the UTC day of an instant.
    /// </summary>
    /// <remarks>
    ///     The selection is random among the posts without a feature in the
    ///     <paramref name="cooldownDays" /> days before that day. If each post is in cooldown, the
    ///     method selects the post with the oldest feature in that period. If the day has a
    ///     featured brewery, the method does not add a row.
    /// </remarks>
    /// <param name="cooldownDays">
    ///     The number of days before the featured day in which the method looks for earlier
    ///     features. The value 0 turns off the cooldown.
    /// </param>
    /// <returns>
    ///     The featured post, or the cause if this call features no post.
    /// </returns>
    /// <exception cref="Microsoft.Data.SqlClient.SqlException">
    ///     Thrown with error 50000 if the database has no <c>Random</c> selection strategy row.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.InvariantViolationException">
    ///     Thrown when <paramref name="instantUtc" /> is not a UTC value.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.InvariantViolationException">
    ///     Thrown when <paramref name="cooldownDays" /> is less than 0.
    /// </exception>
    Task<FeaturedBrewerySelectionResult> FeatureRandomAsync(
        DateTime instantUtc,
        int cooldownDays,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Selects a specified brewery post as the feature for the UTC day of a date.
    /// </summary>
    /// <remarks>If the day has a featured brewery, that brewery stays.</remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.InvariantViolationException">
    ///     Thrown when <paramref name="dayUtc" /> is not a UTC value.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when there is no brewery post with this ID.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown when the day has a featured brewery.
    /// </exception>
    /// <exception cref="Microsoft.Data.SqlClient.SqlException">
    ///     Thrown with error 50000 if the database has no <c>Manual</c> selection strategy row.
    /// </exception>
    Task FeatureManualAsync(
        Guid breweryPostId,
        DateTime dayUtc,
        CancellationToken cancellationToken = default
    );
}
