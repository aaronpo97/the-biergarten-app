namespace Biergarten.Api.Features.Users.Repository;

/// <summary>Defines persistence operations for user follows.</summary>
public interface IUserFollowRepository
{
    /// <summary>Records that one user follows a different user.</summary>
    /// <remarks>
    ///     If the follow already exists, nothing changes. One SQL batch checks that the followed
    ///     user exists.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when no user has the ID <paramref name="followingId" />.
    /// </exception>
    Task FollowAsync(Guid followerId, Guid followingId, CancellationToken cancellationToken);

    /// <summary>Removes a follow.</summary>
    /// <remarks>If the follow does not exist, nothing changes.</remarks>
    Task UnfollowAsync(Guid followerId, Guid followingId, CancellationToken cancellationToken);

    /// <summary>
    ///     Returns <see langword="true" /> if <paramref name="followerId" /> follows
    ///     <paramref name="followingId" />.
    /// </summary>
    Task<bool> IsFollowingAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken
    );
}
