using Features.Users.Services;

namespace Database.Seed.DatabaseHelpers;

public class NoOpTokenService : ITokenService
{
    public string GenerateAccessToken(Guid userId, string username) => string.Empty;

    public Task<string> GenerateRefreshToken(Guid userId, string username) =>
        Task.FromResult(string.Empty);

    public string GenerateConfirmationToken(Guid userId, string username) => string.Empty;

    public Task<ValidatedToken> ValidateRefreshTokenAsync(string token) =>
        throw new NotSupportedException("Token validation is not supported during seeding.");

    public Task<ValidatedToken> ValidateConfirmationTokenAsync(string token) =>
        throw new NotSupportedException("Token validation is not supported during seeding.");

    public Task<RefreshTokenResult> RefreshTokenAsync(string refreshTokenString) =>
        throw new NotSupportedException("Token validation is not supported during seeding.");
}
