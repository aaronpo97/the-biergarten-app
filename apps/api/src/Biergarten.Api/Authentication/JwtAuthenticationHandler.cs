using System.Security.Claims;
using System.Text.Encodings.Web;
using Biergarten.Api.Features.Common;
using Biergarten.Api.Features.Users.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace Biergarten.Api.Authentication;

/// <summary>
///     Validates the JWT access token in the <c>Authorization</c> header, for the <c>JWT</c>
///     authentication scheme.
/// </summary>
public class JwtAuthenticationHandler(
    IOptionsMonitor<JwtAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    ITokenInfrastructure tokenInfrastructure
) : AuthenticationHandler<JwtAuthenticationOptions>(options, logger, encoder)
{
    /// <summary>Validates the access token of the request.</summary>
    /// <remarks>
    ///     Authentication fails when <see cref="JwtAuthenticationOptions.Secret" /> is not set,
    ///     when the <c>Authorization</c> header is absent or is not a <c>Bearer</c> header, or when
    ///     the token is invalid.
    /// </remarks>
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? secret = Options.Secret;

        if (string.IsNullOrWhiteSpace(secret))
            return AuthenticateResult.Fail("JWT secret is not configured");

        if (!Request.Headers.TryGetValue("Authorization", out StringValues authHeaderValue))
            return AuthenticateResult.Fail("Authorization header is missing");

        string authHeader = authHeaderValue.ToString();
        if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return AuthenticateResult.Fail("Invalid authorization header format");

        string token = authHeader.Substring("Bearer ".Length).Trim();

        try
        {
            ClaimsPrincipal claimsPrincipal = await tokenInfrastructure.ValidateJwtAsync(
                token,
                secret
            );
            AuthenticationTicket ticket = new(claimsPrincipal, Scheme.Name);
            return AuthenticateResult.Success(ticket);
        }
        catch (Exception ex)
        {
            return AuthenticateResult.Fail($"Token validation failed: {ex.Message}");
        }
    }

    /// <summary>Writes a JSON response with HTTP 401 Unauthorized.</summary>
    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.ContentType = "application/json";
        Response.StatusCode = 401;

        ResponseBody response = new()
        {
            Message = "Unauthorized: Invalid or missing authentication token",
        };
        await Response.WriteAsJsonAsync(response);
    }
}

/// <summary>The options of the <c>JWT</c> authentication scheme.</summary>
public class JwtAuthenticationOptions : AuthenticationSchemeOptions
{
    /// <summary>
    ///     Gets or sets the value of <c>ACCESS_TOKEN_SECRET</c> that validates tokens.
    /// </summary>
    /// <remarks>The application reads the value one time, at startup.</remarks>
    public string? Secret { get; set; }
}
