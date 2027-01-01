using System.Security.Claims;

namespace Biergarten.Api.Features.Users.Services;

/// <summary>Signs and validates JSON Web Tokens (JWTs).</summary>
public interface ITokenInfrastructure
{
    /// <summary>Generates a signed JWT for a user.</summary>
    string GenerateJwt(Guid userId, string username, DateTime expiry, string secret);

    /// <exception cref="Biergarten.Api.Domain.Exceptions.UnauthorizedException">
    ///     Thrown when the token is expired or invalid.
    /// </exception>
    Task<ClaimsPrincipal> ValidateJwtAsync(string token, string secret);
}
