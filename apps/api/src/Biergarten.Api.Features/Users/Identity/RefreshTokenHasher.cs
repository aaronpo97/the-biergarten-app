using System.Security.Cryptography;
using System.Text;

namespace Biergarten.Api.Features.Users.Identity;

/// <summary>Hashes refresh tokens with SHA-256.</summary>
/// <remarks>
///     A refresh token is a long random value, so a fast hash without a salt is safe. Thus, a
///     lookup is an equality match on the <c>Hash</c> column.
/// </remarks>
public class RefreshTokenHasher : IRefreshTokenHasher
{
    /// <inheritdoc />
    public string Hash(string token) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
