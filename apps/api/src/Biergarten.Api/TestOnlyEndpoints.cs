using System.Security.Claims;
using Biergarten.Api.Features.Common;
using JwtRegisteredClaimNames = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames;

namespace Biergarten.Api;

internal static class TestOnlyEndpoints
{
    extension(WebApplication app)
    {
        /// <summary>
        ///     Maps the endpoints that only the integration tests in <c>Biergarten.Api.Specs</c>
        ///     use.
        /// </summary>
        /// <remarks>Call this method only in the <c>Testing</c> environment.</remarks>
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
