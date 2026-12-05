namespace Biergarten.Api.Features.Users.Repository;

/// <summary>
///     Repository for user profile records, their avatars and their cover photos.
/// </summary>
public interface IUserProfileRepository
{
    /// <summary>
    ///     Creates a new user profile for <paramref name="userAccountId" /> with the given
    ///     <paramref name="biography" /> and returns its <c>UserProfileID</c>.
    /// </summary>
    Task<Guid> CreateProfileAsync(
        Guid userAccountId,
        string biography,
        CancellationToken cancellationToken
    );

    /// <summary>
    ///     Updates the biography of the user profile belonging to
    ///     <paramref name="userAccountId" />.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when no user profile exists for <paramref name="userAccountId" />.
    /// </exception>
    Task UpdateBiographyAsync(
        Guid userAccountId,
        string biography,
        CancellationToken cancellationToken
    );

    /// <summary>
    ///     Sets the city the user profile belonging to <paramref name="userAccountId" /> shows as
    ///     its location, or clears it when <paramref name="cityId" /> is <c>null</c>.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when no user profile exists for <paramref name="userAccountId" />, or when
    ///     <paramref name="cityId" /> names a city that does not exist.
    /// </exception>
    Task UpdateLocationAsync(Guid userAccountId, Guid? cityId, CancellationToken cancellationToken);

    /// <summary>
    ///     Makes <paramref name="photoId" /> the active avatar of the profile belonging to
    ///     <paramref name="userAccountId" />, and closes the previous one.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when no user profile exists for <paramref name="userAccountId" />.
    /// </exception>
    Task SaveAvatarAsync(Guid userAccountId, Guid photoId, CancellationToken cancellationToken);

    /// <summary>
    ///     Makes <paramref name="photoId" /> the active cover photo of the profile belonging to
    ///     <paramref name="userAccountId" />, and closes the previous one.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when no user profile exists for <paramref name="userAccountId" />.
    /// </exception>
    Task SaveCoverPhotoAsync(Guid userAccountId, Guid photoId, CancellationToken cancellationToken);
}
