using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Storage;

namespace Biergarten.Api.Features.Users.Dtos;

/// <summary>Converts user domain entities into API response models.</summary>
public static class UserDtoMapper
{
    /// <summary>The time for which a signed photo URL stays valid.</summary>
    /// <remarks>
    ///     The time is longer than a page visit, and a leaked URL stops working after it.
    /// </remarks>
    public static readonly TimeSpan PhotoUrlLifetime = TimeSpan.FromHours(1);

    /// <summary>
    ///     Converts a user account into the representation that only its owner reads.
    /// </summary>
    public static UserAccountDto ToAccountDto(this UserAccount user) =>
        new(
            UserAccountId: user.UserAccountId,
            Username: user.Username,
            FirstName: user.FirstName,
            LastName: user.LastName,
            Email: user.Email,
            DateOfBirth: user.DateOfBirth,
            CreatedAt: user.CreatedAt,
            UpdatedAt: user.UpdatedAt
        );

    /// <summary>Converts a user account into its public profile.</summary>
    /// <param name="fileStorageProvider">
    ///     Signs the URLs of the avatar and the cover photo. <c>Photo.Hyperlink</c> contains an
    ///     object key and not a URL.
    /// </param>
    public static PublicUserProfileDto ToPublicProfileDto(
        this UserAccount user,
        IFileStorageProvider fileStorageProvider
    )
    {
        return new PublicUserProfileDto(
            UserAccountId: user.UserAccountId,
            Username: user.Username,
            FirstName: user.FirstName,
            LastName: user.LastName,
            Biography: user.UserProfile?.Biography ?? string.Empty,
            AvatarUrl: SignPhotoKey(user.UserAvatar?.Photo?.Hyperlink, fileStorageProvider),
            CoverPhotoUrl: SignPhotoKey(user.UserCoverPhoto?.Photo?.Hyperlink, fileStorageProvider),
            Location: ToProfileLocationDto(user.UserProfile?.City),
            CreatedAt: user.CreatedAt,
            FollowerCount: user.FollowerCount,
            FollowingCount: user.FollowingCount
        );
    }

    public static FollowedUserDto ToFollowedUserDto(
        this FollowedUser followed,
        IFileStorageProvider fileStorageProvider
    ) =>
        new(
            followed.UserAccountId,
            followed.Username,
            followed.FirstName,
            followed.LastName,
            SignPhotoKey(followed.AvatarKey, fileStorageProvider),
            followed.FollowedAt
        );

    /// <summary>
    ///     Returns the location, or <see langword="null" /> for a profile with no city.
    /// </summary>
    /// <remarks>A client shows its own default for <see langword="null" />.</remarks>
    private static ProfileLocationDto? ToProfileLocationDto(City? city) =>
        city is null
            ? null
            : new ProfileLocationDto(
                CityId: city.CityId,
                CityName: city.CityName,
                StateProvinceName: city.StateProvince?.StateProvinceName ?? string.Empty,
                StateProvinceCode: city.StateProvince?.Iso31662 ?? string.Empty,
                CountryName: city.StateProvince?.Country?.CountryName ?? string.Empty,
                CountryCode: city.StateProvince?.Country?.Iso31661 ?? string.Empty
            );

    private static string SignPhotoKey(
        string? photoKey,
        IFileStorageProvider fileStorageProvider
    ) =>
        string.IsNullOrWhiteSpace(photoKey)
            ? string.Empty
            : fileStorageProvider.GetPresignedUrl(photoKey, PhotoUrlLifetime);
}
