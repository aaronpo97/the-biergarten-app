namespace Biergarten.Api.Features.Users.Repository;

/// <summary>Defines persistence operations for user profiles, avatars and cover photos.</summary>
public interface IUserProfileRepository
{
    /// <summary>Creates the profile of a user account and returns the profile ID.</summary>
    Task<Guid> CreateProfileAsync(
        Guid userAccountId,
        string biography,
        CancellationToken cancellationToken
    );

    /// <summary>Updates the biography on the profile of a user account.</summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the user account has no profile.
    /// </exception>
    Task UpdateBiographyAsync(
        Guid userAccountId,
        string biography,
        CancellationToken cancellationToken
    );

    /// <summary>Sets the city that a profile shows as its location.</summary>
    /// <remarks>
    ///     If <paramref name="cityId" /> is <see langword="null" />, the method removes the
    ///     location.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the user account has no profile, or when the city does not exist.
    /// </exception>
    Task UpdateLocationAsync(Guid userAccountId, Guid? cityId, CancellationToken cancellationToken);

    /// <summary>
    ///     Makes a photo the active avatar of a user account and closes the previous avatar.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the user account has no profile.
    /// </exception>
    Task SaveAvatarAsync(Guid userAccountId, Guid photoId, CancellationToken cancellationToken);

    /// <summary>
    ///     Makes a photo the active cover photo of a user account and closes the previous one.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the user account has no profile.
    /// </exception>
    Task SaveCoverPhotoAsync(Guid userAccountId, Guid photoId, CancellationToken cancellationToken);
}
