using System.Security.Cryptography;
using System.Text;

namespace Biergarten.Api.Features.Users.Identity;

/// <summary>Hashes refresh tokens using SHA-256.</summary>
/// <remarks>
///     Unlike password hashing, refresh tokens are already high-entropy random values, so a fast,
///     unsalted digest is used -- this keeps lookups a simple equality match on the
///     <c>Hash</c> column rather than requiring a scan with a per-row verify.
/// </remarks>
public class RefreshTokenHasher : IRefreshTokenHasher
{
    /// <inheritdoc />
    public string Hash(string token) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
