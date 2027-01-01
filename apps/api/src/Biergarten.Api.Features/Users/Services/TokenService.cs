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
///     Implements <see cref="ITokenService" /> with one secret from configuration for each token
///     type.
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
    ///     Thrown when <c>ACCESS_TOKEN_SECRET</c>, <c>REFRESH_TOKEN_SECRET</c> or
    ///     <c>CONFIRMATION_TOKEN_SECRET</c> is not set.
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

    /// <summary>Signs a refresh token and does not store it.</summary>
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
    ///     Validates a refresh token, and finds its active row in <c>Auth.UserRefreshToken</c>.
    /// </summary>
    /// <exception cref="UnauthorizedException">
    ///     Thrown when the token is invalid or expired, or when it has no active row. A token has
    ///     no active row if it was revoked or if the service did not issue it.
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

    /// <summary>Validates a token of any type and reads its user ID and username.</summary>
    /// <param name="tokenType">
    ///     The name of the token type for error messages, for example "access".
    /// </param>
    /// <exception cref="UnauthorizedException">
    ///     Thrown when the token is invalid or expired, when a required claim is absent, or when
    ///     the user ID is not a <see cref="Guid" />.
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
