using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Biergarten.Api.Domain.Exceptions;

namespace Biergarten.Api.Features.Common;

/// <summary>
///     Extension methods for reading well-known claims off an authenticated
///     <see cref="ClaimsPrincipal" />.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>
    ///     Extracts the authenticated caller's user ID from the validated access token's
    ///     <c>sub</c> claim.
    /// </summary>
    /// <exception cref="UnauthorizedException">
    ///     Thrown when the claim is missing or malformed.
    /// </exception>
    public static Guid GetAuthenticatedUserId(this ClaimsPrincipal user) =>
        user.GetAuthenticatedUserIdOrNull()
        ?? throw new UnauthorizedException("Access token is missing a valid user ID claim");

    /// <summary>
    ///     Extracts the caller's user ID from the <c>sub</c> claim when present and valid, or
    ///     <see langword="null" /> for an anonymous or unauthenticated caller.
    /// </summary>
    public static Guid? GetAuthenticatedUserIdOrNull(this ClaimsPrincipal user)
    {
        string? userIdClaim = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return Guid.TryParse(userIdClaim, out Guid userId) ? userId : null;
    }
}
