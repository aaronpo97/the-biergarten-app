using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Identity;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Api.Features.Users.Services;

/// <summary>
///     Default implementation of <see cref="ITokenService" /> that generates and validates JWTs
///     for access, refresh, and confirmation flows using secrets read from configuration.
/// </summary>
public class TokenService : ITokenService
{
    private readonly string _accessTokenSecret;
    private readonly string _confirmationTokenSecret;
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly string _refreshTokenSecret;
    private readonly ITokenInfrastructure _tokenInfrastructure;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <exception cref="InvalidOperationException">
    ///     Thrown when any of the <c>ACCESS_TOKEN_SECRET</c>, <c>REFRESH_TOKEN_SECRET</c>, or
    ///     <c>CONFIRMATION_TOKEN_SECRET</c> configuration values are not set.
    /// </exception>
    public TokenService(
        ITokenInfrastructure tokenInfrastructure,
        IRefreshTokenHasher refreshTokenHasher,
        IRefreshTokenRepository refreshTokenRepository,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration
    )
    {
        _tokenInfrastructure = tokenInfrastructure;
        _refreshTokenHasher = refreshTokenHasher;
        _refreshTokenRepository = refreshTokenRepository;
        _userManager = userManager;

        _accessTokenSecret = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.AccessTokenSecret
        );

        _refreshTokenSecret = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.RefreshTokenSecret
        );

        _confirmationTokenSecret = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.ConfirmationTokenSecret
        );
    }

    /// <inheritdoc />
    public string GenerateAccessToken(Guid userId, string username)
    {
        DateTime expiresAt = DateTime.UtcNow.AddHours(TokenServiceExpirationHours.AccessTokenHours);
        return _tokenInfrastructure.GenerateJwt(userId, username, expiresAt, _accessTokenSecret);
    }

    /// <inheritdoc />
    public async Task<string> GenerateRefreshToken(Guid userId, string username)
    {
        string token = SignRefreshToken(userId, username);

        await _refreshTokenRepository.AddAsync(
            new RefreshToken { UserAccountId = userId, Hash = _refreshTokenHasher.Hash(token) }
        );

        return token;
    }

    /// <summary>Signs a refresh JWT without persisting it.</summary>
    private string SignRefreshToken(Guid userId, string username)
    {
        DateTime expiresAt = DateTime.UtcNow.AddHours(
            TokenServiceExpirationHours.RefreshTokenHours
        );
        return _tokenInfrastructure.GenerateJwt(userId, username, expiresAt, _refreshTokenSecret);
    }

    /// <inheritdoc />
    public string GenerateConfirmationToken(Guid userId, string username)
    {
        DateTime expiresAt = DateTime.UtcNow.AddHours(
            TokenServiceExpirationHours.ConfirmationTokenHours
        );
        return _tokenInfrastructure.GenerateJwt(
            userId,
            username,
            expiresAt,
            _confirmationTokenSecret
        );
    }

    /// <inheritdoc />
    public async Task<ValidatedToken> ValidateRefreshTokenAsync(string token)
    {
        (ValidatedToken validated, _) = await ValidateAndLoadStoredRefreshTokenAsync(token);
        return validated;
    }

    /// <inheritdoc />
    public async Task<ValidatedToken> ValidateConfirmationTokenAsync(string token)
    {
        return await ValidateTokenInternalAsync(token, _confirmationTokenSecret, "confirmation");
    }

    /// <inheritdoc />
    public async Task<RefreshTokenResult> RefreshTokenAsync(string refreshTokenString)
    {
        (ValidatedToken validated, RefreshToken stored) =
            await ValidateAndLoadStoredRefreshTokenAsync(refreshTokenString);

        ApplicationUser? user = await _userManager.FindByIdAsync(validated.UserId.ToString());
        if (user == null)
            throw new UnauthorizedException("User account not found");

        string newAccess = GenerateAccessToken(user.Id, user.UserName);
        string newRefresh = SignRefreshToken(user.Id, user.UserName);
        var newRefreshToken = new RefreshToken
        {
            UserAccountId = user.Id,
            Hash = _refreshTokenHasher.Hash(newRefresh),
        };

        await _refreshTokenRepository.RotateAsync(stored, newRefreshToken);

        return new RefreshTokenResult(user.Id, user.UserName, newRefresh, newAccess);
    }

    /// <summary>
    ///     Validates <paramref name="token" />'s signature/expiry, then confirms it is still on
    ///     record and active (unrevoked, unexpired) in <c>Auth.UserRefreshToken</c>.
    /// </summary>
    /// <exception cref="UnauthorizedException">
    ///     Thrown when the token fails signature/expiry validation, or when no matching active
    ///     token is on record -- covering a token that was never issued, was already
    ///     rotated/revoked, or outlived its database record.
    /// </exception>
    private async Task<(
        ValidatedToken Validated,
        RefreshToken Stored
    )> ValidateAndLoadStoredRefreshTokenAsync(string token)
    {
        ValidatedToken validated = await ValidateTokenInternalAsync(
            token,
            _refreshTokenSecret,
            "refresh"
        );
        RefreshToken stored =
            await _refreshTokenRepository.GetByTokenAsync(token)
            ?? throw new UnauthorizedException(
                "Refresh token is invalid, expired, or has already been used"
            );

        return (validated, stored);
    }

    /// <summary>
    ///     Performs the shared validation logic for access, refresh, and confirmation tokens:
    ///     validates the JWT signature/expiration, then extracts and parses the user ID and
    ///     username claims.
    /// </summary>
    /// <param name="tokenType">
    ///     A human-readable label (e.g. "access", "refresh", "confirmation") used in error
    ///     messages.
    /// </param>
    /// <exception cref="UnauthorizedException">
    ///     Thrown when required claims are missing, the user ID claim is not a valid
    ///     <see cref="Guid" />, or the underlying token validation fails for any other reason (e.g.
    ///     expired or invalid signature).
    /// </exception>
    private async Task<ValidatedToken> ValidateTokenInternalAsync(
        string token,
        string secret,
        string tokenType
    )
    {
        try
        {
            ClaimsPrincipal principal = await _tokenInfrastructure.ValidateJwtAsync(token, secret);

            string? userIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            string? usernameClaim = principal.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(usernameClaim))
                throw new UnauthorizedException(
                    $"Invalid {tokenType} token: missing required claims"
                );

            if (!Guid.TryParse(userIdClaim, out Guid userId))
                throw new UnauthorizedException($"Invalid {tokenType} token: malformed user ID");

            return new ValidatedToken(userId, usernameClaim, principal);
        }
        catch (UnauthorizedException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw new UnauthorizedException($"Failed to validate {tokenType} token: {e.Message}");
        }
    }
}
