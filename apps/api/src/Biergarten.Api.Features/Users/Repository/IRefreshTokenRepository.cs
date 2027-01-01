using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Users.Repository;

/// <summary>Stores the hashes of refresh tokens in <c>Auth.UserRefreshToken</c>.</summary>
public interface IRefreshTokenRepository
{
    /// <summary>
    ///     Gets the stored row of a refresh token, or <see langword="null" /> if the token is
    ///     unknown, revoked or expired.
    /// </summary>
    Task<RefreshToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Inserts a refresh token and sets its <see cref="RefreshToken.UserRefreshTokenId" /> to
    ///     the new ID.
    /// </summary>
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Revokes <paramref name="oldToken" /> and inserts <paramref name="newToken" /> in one
    ///     transaction.
    /// </summary>
    /// <remarks>
    ///     The method sets <see cref="RefreshToken.UserRefreshTokenId" /> on
    ///     <paramref name="newToken" /> to the new ID. If the insert fails,
    ///     <paramref name="oldToken" /> stays valid.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.UnauthorizedException">
    ///     Thrown when a different request already revoked <paramref name="oldToken" />. In that
    ///     case the method inserts no token.
    /// </exception>
    Task RotateAsync(
        RefreshToken oldToken,
        RefreshToken newToken,
        CancellationToken cancellationToken = default
    );
}
