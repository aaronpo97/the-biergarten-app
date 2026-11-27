namespace Biergarten.Api.Features.Users.Dtos;

/// <summary>
///     The caller's own account, including private fields such as <c>Email</c> and
///     <c>DateOfBirth</c>. Never returned for another user.
/// </summary>
public record UserAccountDto(
    Guid UserAccountId,
    string Username,
    string FirstName,
    string LastName,
    string Email,
    DateTime DateOfBirth,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

/// <summary>
///     Represents the subset of a user account that is safe to expose on a public profile.
/// </summary>
/// <param name="CoverPhotoUrl">
///     A signed URL for the account's current cover photo, or an empty string when it has none.
/// </param>
/// <param name="Location">
///     The city the profile shows as its location, or <c>null</c> when it has none.
/// </param>
public record PublicUserProfileDto(
    Guid UserAccountId,
    string Username,
    string FirstName,
    string LastName,
    string Biography,
    string AvatarUrl,
    string CoverPhotoUrl,
    ProfileLocationDto? Location,
    DateTime CreatedAt,
    int FollowerCount,
    int FollowingCount
);

/// <summary>
///     A public profile's location: the city it points at, named well enough for a client to label
///     it and identified well enough for a client to offer it back when editing.
/// </summary>
/// <param name="StateProvinceCode">
///     The ISO 3166-2 code of the city's state or province, for example <c>US-OR</c>.
/// </param>
/// <param name="CountryCode">
///     The ISO 3166-1 alpha-2 code of the city's country, for example <c>US</c>.
/// </param>
public record ProfileLocationDto(
    Guid CityId,
    string CityName,
    string StateProvinceName,
    string StateProvinceCode,
    string CountryName,
    string CountryCode
);

public record FollowedUserDto(
    Guid UserAccountId,
    string Username,
    string FirstName,
    string LastName,
    string AvatarUrl,
    DateTime FollowedAt
);

public record FollowStatusDto(bool IsFollowing);
