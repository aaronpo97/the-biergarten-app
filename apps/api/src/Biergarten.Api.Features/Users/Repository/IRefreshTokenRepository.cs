using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Users.Repository;

/// <summary>Persists refresh tokens (hashed) against <c>Auth.UserRefreshToken</c>.</summary>
public interface IRefreshTokenRepository
{
    /// <summary>
    ///     Looks up the stored refresh token matching the SHA-256 hash of
    ///     <paramref name="token" />, or <see langword="null" /> if none exists, has been revoked,
    ///     or has expired.
    /// </summary>
    Task<RefreshToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Inserts <paramref name="refreshToken" />, populating its
    ///     <see cref="RefreshToken.UserRefreshTokenId" /> with the generated ID.
    /// </summary>
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Atomically revokes <paramref name="oldToken" /> and inserts <paramref name="newToken" />
    ///     in a single transaction, populating <paramref name="newToken" />'s
    ///     <see cref="RefreshToken.UserRefreshTokenId" /> with the generated ID.
    /// </summary>
    /// <remarks>
    ///     Rotation either fully succeeds or leaves <paramref name="oldToken" /> unrevoked -- a
    ///     failure never burns the old token without a replacement on record.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.UnauthorizedException">
    ///     Thrown when <paramref name="oldToken" /> was already revoked by another request, in which
    ///     case no replacement is inserted.
    /// </exception>
    Task RotateAsync(
        RefreshToken oldToken,
        RefreshToken newToken,
        CancellationToken cancellationToken = default
    );
}
