using System.Security.Claims;

namespace Biergarten.Api.Features.Users.Services;

/// <summary>Identifies the purpose of a token.</summary>
public enum TokenType
{
    /// <summary>A short-lived token that authorizes API requests.</summary>
    AccessToken,

    /// <summary>A long-lived token that gets new access tokens.</summary>
    RefreshToken,

    /// <summary>A short-lived token that confirms a user account.</summary>
    ConfirmationToken,
}

/// <summary>The identity from a valid token.</summary>
public record ValidatedToken(Guid UserId, string Username, ClaimsPrincipal Principal);

/// <summary>The new tokens from a token refresh.</summary>
public record RefreshTokenResult(
    Guid UserId,
    string Username,
    string RefreshToken,
    string AccessToken
);

/// <summary>The lifetime of each token type, in hours.</summary>
public static class TokenServiceExpirationHours
{
    /// <summary>1 hour.</summary>
    public const double AccessTokenHours = 1;

    /// <summary>21 days.</summary>
    public const double RefreshTokenHours = 504;

    /// <summary>30 minutes.</summary>
    public const double ConfirmationTokenHours = 0.5;
}

/// <summary>Generates and validates access, refresh and confirmation tokens.</summary>
public interface ITokenService
{
    /// <summary>Generates an access token.</summary>
    /// <remarks>
    ///     The lifetime is <see cref="TokenServiceExpirationHours.AccessTokenHours" />.
    /// </remarks>
    string GenerateAccessToken(Guid userId, string username);

    /// <summary>
    ///     Generates a refresh token and stores its hash in <c>Auth.UserRefreshToken</c>.
    /// </summary>
    /// <remarks>
    ///     The lifetime is <see cref="TokenServiceExpirationHours.RefreshTokenHours" />. The stored
    ///     hash lets the service revoke the token.
    /// </remarks>
    Task<string> GenerateRefreshToken(Guid userId, string username);

    /// <summary>Generates a confirmation token.</summary>
    /// <remarks>
    ///     The lifetime is <see cref="TokenServiceExpirationHours.ConfirmationTokenHours" />.
    /// </remarks>
    string GenerateConfirmationToken(Guid userId, string username);

    /// <summary>
    ///     Validates the signature and expiry of a refresh token, and checks that its stored row is
    ///     active.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.UnauthorizedException">
    ///     Thrown when the token is invalid, expired, revoked or unknown, or when its claims are
    ///     absent or malformed.
    /// </exception>
    Task<ValidatedToken> ValidateRefreshTokenAsync(string token);

    /// <summary>Validates the signature and expiry of a confirmation token.</summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.UnauthorizedException">
    ///     Thrown when the token is invalid or expired, or when its claims are absent or malformed.
    /// </exception>
    Task<ValidatedToken> ValidateConfirmationTokenAsync(string token);

    /// <summary>Exchanges a refresh token for a new access token and a new refresh token.</summary>
    /// <remarks>
    ///     The method revokes the supplied token, so a caller can use each refresh token only one
    ///     time.
    /// </remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.UnauthorizedException">
    ///     Thrown when the refresh token is invalid, expired or revoked, or when its user account
    ///     does not exist.
    /// </exception>
    Task<RefreshTokenResult> RefreshTokenAsync(string refreshTokenString);
}
