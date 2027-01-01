namespace Biergarten.Api.Features.Users.Repository;

/// <summary>Holds one followed user.</summary>
/// <param name="AvatarKey">
///     The storage key of the active avatar, or <see langword="null" /> when the user has none.
/// </param>
public record FollowedUser(
    Guid UserAccountId,
    string Username,
    string FirstName,
    string LastName,
    string? AvatarKey,
    DateTime FollowedAt
);
