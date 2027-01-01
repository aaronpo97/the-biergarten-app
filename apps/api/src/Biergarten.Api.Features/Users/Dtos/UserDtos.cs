namespace Biergarten.Api.Features.Users.Dtos;

/// <summary>
///     The account of the caller, with private fields such as <c>Email</c> and <c>DateOfBirth</c>.
/// </summary>
/// <remarks>The API does not return this type for a different user.</remarks>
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

/// <summary>The fields of a user account that are safe to show publicly.</summary>
/// <param name="CoverPhotoUrl">
///     A signed URL of the cover photo, or an empty string when the account has none.
/// </param>
/// <param name="Location">
///     The location that the profile shows, or <see langword="null" /> when it has none.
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

/// <summary>The city that a public profile shows as its location.</summary>
/// <remarks>A client uses the names as a label and the ID as the value of an edit field.</remarks>
/// <param name="StateProvinceCode">
///     The ISO 3166-2 code of the state or province, for example <c>US-OR</c>.
/// </param>
/// <param name="CountryCode">
///     The ISO 3166-1 alpha-2 code of the country, for example <c>US</c>.
/// </param>
public record ProfileLocationDto(
    Guid CityId,
    string CityName,
    string StateProvinceName,
    string StateProvinceCode,
    string CountryName,
    string CountryCode
);

/// <summary>Represents a user that an account follows.</summary>
/// <param name="AvatarUrl">
///     A signed URL of the avatar, or an empty string when the user has none.
/// </param>
public record FollowedUserDto(
    Guid UserAccountId,
    string Username,
    string FirstName,
    string LastName,
    string AvatarUrl,
    DateTime FollowedAt
);

/// <summary>Shows whether the caller follows a user.</summary>
public record FollowStatusDto(bool IsFollowing);
