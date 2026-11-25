namespace Biergarten.Api.Features.Users.Identity;

/// <summary>Service for hashing refresh tokens for storage/lookup.</summary>
public interface IRefreshTokenHasher
{
    /// <summary>Hashes a refresh token for storage in the <c>Hash</c> column.</summary>
    public string Hash(string token);
}
