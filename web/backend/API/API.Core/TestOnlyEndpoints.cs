using System.Security.Claims;
using Shared.Contracts;
using JwtRegisteredClaimNames = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames;

namespace API.Core;

internal static class TestOnlyEndpoints
{
    extension(WebApplication app)
    {
        /// <summary>
        ///     Maps endpoints that exist only to support integration tests (see
        ///     <c>API.Specs</c>) and are never registered outside the <c>Testing</c>
        ///     environment.
        /// </summary>
        public void MapTestOnlyEndpoints()
        {
            app.MapGet(
                    "/api/protected",
                    (ClaimsPrincipal user) =>
                    {
                        Guid? userId = user.GetAuthenticatedUserIdOrNull();
                        string? username = user.FindFirst(
                            JwtRegisteredClaimNames.UniqueName
                        )?.Value;

                        return Results.Ok(
                            new ResponseBody<object>
                            {
                                Message = "Protected endpoint accessed successfully",
                                Payload = new { userId, username },
                            }
                        );
                    }
                )
                .RequireAuthorization(policy =>
                    policy.AddAuthenticationSchemes("JWT").RequireAuthenticatedUser()
                );
        }
    }
}
