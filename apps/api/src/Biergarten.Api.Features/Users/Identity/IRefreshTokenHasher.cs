namespace Biergarten.Api.Features.Users.Identity;

/// <summary>Hashes refresh tokens for storage and lookup.</summary>
public interface IRefreshTokenHasher
{
    /// <summary>Returns the value for the <c>Hash</c> column.</summary>
    /// <remarks>The same token always gives the same hash.</remarks>
    public string Hash(string token);
}
