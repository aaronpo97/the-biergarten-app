using Biergarten.Api.Features.Common;
using Biergarten.Api.Features.Users.Commands.Account.DeleteAccount;
using Biergarten.Api.Features.Users.Commands.Account.UpdateEmail;
using Biergarten.Api.Features.Users.Commands.Account.UpdatePassword;
using Biergarten.Api.Features.Users.Commands.Account.UpdateUsername;
using Biergarten.Api.Features.Users.Commands.Authentication.ConfirmUser;
using Biergarten.Api.Features.Users.Commands.Authentication.Login;
using Biergarten.Api.Features.Users.Commands.Authentication.RefreshToken;
using Biergarten.Api.Features.Users.Commands.Authentication.RegisterUser;
using Biergarten.Api.Features.Users.Commands.Authentication.ResendConfirmationEmail;
using Biergarten.Api.Features.Users.Commands.Profile.UpdateProfile;
using Biergarten.Api.Features.Users.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Users.Controllers;

/// <summary>
///     Handles user authentication concerns: registration, login, email confirmation, token
///     refresh, and self-service account management.
/// </summary>
/// <remarks>
///     The controller is decorated with <c>[Authorize(AuthenticationSchemes = "JWT")]</c> by
///     default, but most actions opt out via <c>[AllowAnonymous]</c> since they are entry points
///     used before a caller holds a token.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "JWT")]
public class AuthController(IMediator mediator) : ControllerBase
{
    /// <summary>Registers a new user account.</summary>
    /// <remarks>
    ///     Anonymous access. Returns 201 Created with the new account's ID, username, and issued
    ///     tokens. Returns 409 Conflict if the username or email is already taken.
    /// </remarks>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<ResponseBody<RegistrationPayload>>> Register(
        [FromBody] RegisterUserCommand command,
        CancellationToken cancellationToken
    )
    {
        RegistrationPayload payload = await mediator.Send(command, cancellationToken);
        return Created(
            "/",
            new ResponseBody<RegistrationPayload>
            {
                Message = "User registered successfully.",
                Payload = payload,
            }
        );
    }

    /// <summary>
    ///     Authenticates a user by username and password and issues a new access/refresh token
    ///     pair.
    /// </summary>
    /// <remarks>
    ///     Anonymous access. Returns 200 OK with the tokens, or 401 Unauthorized if the credentials
    ///     are invalid.
    /// </remarks>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ResponseBody<LoginPayload>>> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken
    )
    {
        LoginPayload payload = await mediator.Send(command, cancellationToken);
        return Ok(
            new ResponseBody<LoginPayload>
            {
                Message = "Logged in successfully.",
                Payload = payload,
            }
        );
    }

    /// <summary>Confirms a user account using a confirmation token.</summary>
    /// <remarks>
    ///     Requires a valid JWT bearer token (no <c>[AllowAnonymous]</c> override). Returns 200 OK
    ///     on success, or 401 Unauthorized if <paramref name="token" /> is invalid or expired.
    /// </remarks>
    [HttpPost("confirm")]
    public async Task<ActionResult<ResponseBody<ConfirmationPayload>>> Confirm(
        [FromQuery] string token,
        CancellationToken cancellationToken
    )
    {
        ConfirmationPayload payload = await mediator.Send(
            new ConfirmUserCommand(token),
            cancellationToken
        );
        return Ok(
            new ResponseBody<ConfirmationPayload>
            {
                Message = "User with ID " + payload.UserAccountId + " is confirmed.",
                Payload = payload,
            }
        );
    }

    /// <summary>
    ///     Resends the account confirmation email for the given user, generating a fresh
    ///     confirmation token.
    /// </summary>
    /// <remarks>
    ///     Requires a valid JWT bearer token (no <c>[AllowAnonymous]</c> override). Always returns
    ///     200 OK, even if <paramref name="userId" /> does not exist or the account is already
    ///     confirmed, to avoid user enumeration.
    /// </remarks>
    [HttpPost("confirm/resend")]
    public async Task<ActionResult<ResponseBody>> ResendConfirmation(
        [FromQuery] Guid userId,
        CancellationToken cancellationToken
    )
    {
        await mediator.Send(new ResendConfirmationEmailCommand(userId), cancellationToken);
        return Ok(new ResponseBody { Message = "confirmation email has been resent" });
    }

    /// <summary>Exchanges a valid refresh token for a new access/refresh token pair.</summary>
    /// <remarks>
    ///     Anonymous access. The refresh token is supplied via the <c>X-Refresh-Token</c> header,
    ///     not the request body. Returns 200 OK with the new tokens, 400 Bad Request if the header
    ///     is missing, or 401 Unauthorized if the refresh token is invalid or expired.
    /// </remarks>
    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<ResponseBody<LoginPayload>>> Refresh(
        [FromHeader(Name = "X-Refresh-Token")] string? refreshToken,
        CancellationToken cancellationToken
    )
    {
        LoginPayload payload = await mediator.Send(
            new RefreshTokenCommand(refreshToken ?? string.Empty),
            cancellationToken
        );
        return Ok(
            new ResponseBody<LoginPayload>
            {
                Message = "Token refreshed successfully.",
                Payload = payload,
            }
        );
    }

    /// <summary>Changes the authenticated user's username.</summary>
    /// <remarks>
    ///    Returns 200 OK with the updated username, or 409 Conflict if it is already taken.
    /// </remarks>
    [HttpPatch("username")]
    public async Task<ActionResult<ResponseBody<UpdateUsernamePayload>>> UpdateUsername(
        [FromBody] UpdateUsernameRequest request,
        CancellationToken cancellationToken
    )
    {
        UpdateUsernamePayload payload = await mediator.Send(
            new UpdateUsernameCommand(User.GetAuthenticatedUserId(), request.NewUsername),
            cancellationToken
        );
        return Ok(
            new ResponseBody<UpdateUsernamePayload>
            {
                Message = "Username updated successfully.",
                Payload = payload,
            }
        );
    }

    /// <summary>Changes the authenticated user's email address.</summary>
    /// <remarks>
    ///     Returns 200 OK with the updated (now unconfirmed) email address, or 409 Conflict if it
    ///     is already in use. The caller should use <c>POST /api/auth/confirm/resend</c> to
    ///     re-confirm.
    /// </remarks>
    [HttpPatch("email")]
    public async Task<ActionResult<ResponseBody<UpdateEmailPayload>>> UpdateEmail(
        [FromBody] UpdateEmailRequest request,
        CancellationToken cancellationToken
    )
    {
        UpdateEmailPayload payload = await mediator.Send(
            new UpdateEmailCommand(User.GetAuthenticatedUserId(), request.NewEmail),
            cancellationToken
        );
        return Ok(
            new ResponseBody<UpdateEmailPayload>
            {
                Message = "Email updated successfully.",
                Payload = payload,
            }
        );
    }

    /// <summary>Changes the authenticated user's password.</summary>
    /// <remarks>
    ///     Returns 200 OK on success, or 401 Unauthorized if <c>CurrentPassword</c> does not match
    ///     the account's current password.
    /// </remarks>
    [HttpPatch("password")]
    public async Task<ActionResult<ResponseBody<UpdatePasswordPayload>>> UpdatePassword(
        [FromBody] UpdatePasswordRequest request,
        CancellationToken cancellationToken
    )
    {
        UpdatePasswordPayload payload = await mediator.Send(
            new UpdatePasswordCommand(
                User.GetAuthenticatedUserId(),
                request.CurrentPassword,
                request.NewPassword
            ),
            cancellationToken
        );
        return Ok(
            new ResponseBody<UpdatePasswordPayload>
            {
                Message = "Password updated successfully.",
                Payload = payload,
            }
        );
    }

    /// <summary>
    ///    Updates the authenticated user's profile fields (first name, last name, date of birth).
    /// </summary>
    /// <remarks>Returns 200 OK with the updated profile.</remarks>
    [HttpPatch("profile")]
    public async Task<ActionResult<ResponseBody<UpdateProfilePayload>>> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken
    )
    {
        UpdateProfilePayload payload = await mediator.Send(
            new UpdateProfileCommand(
                User.GetAuthenticatedUserId(),
                request.FirstName,
                request.LastName,
                request.DateOfBirth
            ),
            cancellationToken
        );
        return Ok(
            new ResponseBody<UpdateProfilePayload>
            {
                Message = "Profile updated successfully.",
                Payload = payload,
            }
        );
    }

    /// <summary>Permanently deletes the authenticated user's account.</summary>
    /// <remarks>
    ///     Returns 200 OK on success, or 409 Conflict if the account still has associated posts,
    ///     comments, or photos.
    /// </remarks>
    [HttpDelete("account")]
    public async Task<ActionResult<ResponseBody>> DeleteAccount(CancellationToken cancellationToken)
    {
        await mediator.Send(
            new DeleteAccountCommand(User.GetAuthenticatedUserId()),
            cancellationToken
        );
        return Ok(new ResponseBody { Message = "Account deleted successfully." });
    }
}
