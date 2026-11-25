namespace Biergarten.Api.Features.Users.Repository;

/// <summary>
///     Defines persistence operations for user follow relationships.
/// </summary>
public interface IUserFollowRepository
{
    /// <summary>
    ///     Records that <paramref name="followerId" /> follows <paramref name="followingId" />. A
    ///     no-op if the relationship already exists.
    /// </summary>
    Task FollowAsync(Guid followerId, Guid followingId, CancellationToken cancellationToken);

    /// <summary>
    ///     Removes the relationship where <paramref name="followerId" /> follows
    ///     <paramref name="followingId" />. A no-op if no such relationship exists.
    /// </summary>
    Task UnfollowAsync(Guid followerId, Guid followingId, CancellationToken cancellationToken);

    /// <summary>
    ///     Determines whether <paramref name="followerId" /> follows
    ///     <paramref name="followingId" />.
    /// </summary>
    Task<bool> IsFollowingAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken
    );
}
