using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Users.Repository;

/// <summary>Reads user accounts with all their audit fields, and reads lists of accounts.</summary>
/// <remarks>
///     <see cref="Microsoft.AspNetCore.Identity.UserManager{TUser}" /> does all other account
///     operations, because <c>IUserStore</c> has no equivalent of these reads.
/// </remarks>
public interface IUserListRepository
{
    /// <summary>Gets a user account, or <see langword="null" /> if it does not exist.</summary>
    Task<UserAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Gets user accounts, newest first.</summary>
    /// <param name="limit">The value <see langword="null" /> means no limit.</param>
    /// <param name="offset">The value <see langword="null" /> means zero.</param>
    Task<IEnumerable<UserAccount>> GetAllAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    );

    /// <summary>Gets one page of the users that an account follows, newest follow first.</summary>
    Task<IEnumerable<FollowedUser>> GetFollowingAsync(
        Guid userAccountId,
        int limit,
        int offset,
        CancellationToken cancellationToken = default
    );
}
