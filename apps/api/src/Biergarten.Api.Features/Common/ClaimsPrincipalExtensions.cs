using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Biergarten.Api.Domain.Exceptions;

namespace Biergarten.Api.Features.Common;

/// <summary>Reads claims from a <see cref="ClaimsPrincipal" />.</summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>
    ///     Returns the user ID from the <c>sub</c> claim of the caller's access token.
    /// </summary>
    /// <exception cref="UnauthorizedException">
    ///     Thrown when the claim is absent or is not a GUID.
    /// </exception>
    public static Guid GetAuthenticatedUserId(this ClaimsPrincipal user) =>
        user.GetAuthenticatedUserIdOrNull()
        ?? throw new UnauthorizedException("Access token is missing a valid user ID claim");

    /// <summary>
    ///     Returns the user ID from the <c>sub</c> claim, or <see langword="null" /> when the claim
    ///     is absent or invalid.
    /// </summary>
    public static Guid? GetAuthenticatedUserIdOrNull(this ClaimsPrincipal user)
    {
        string? userIdClaim = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return Guid.TryParse(userIdClaim, out Guid userId) ? userId : null;
    }
}
