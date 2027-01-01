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
///     Provides HTTP endpoints for registration, login, email confirmation, token refresh and
///     account management.
/// </summary>
/// <remarks>
///     Requests require JWT authentication unless the endpoint allows anonymous access.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "JWT")]
public class AuthController(IMediator mediator) : ControllerBase
{
    /// <summary>Registers a new user account.</summary>
    /// <remarks>
    ///     This endpoint permits anonymous access. It returns 201 Created with the new tokens, or
    ///     409 Conflict if an account has the username or email.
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

    /// <summary>Authenticates a user by username and password and issues new tokens.</summary>
    /// <remarks>
    ///     This endpoint permits anonymous access. It returns 200 OK with the tokens, or 401
    ///     Unauthorized if the credentials are incorrect.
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

    /// <summary>Confirms a user account with a confirmation token.</summary>
    /// <remarks>
    ///     The request also requires an access token. The endpoint returns 200 OK, or 401
    ///     Unauthorized if <paramref name="token" /> is invalid or expired.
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
    ///     Sends the account confirmation email again, with a new confirmation token.
    /// </summary>
    /// <remarks>
    ///     The request requires an access token. The endpoint returns 200 OK also when the user
    ///     does not exist or the account is already confirmed. Thus, a caller cannot find which
    ///     accounts exist.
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

    /// <summary>
    ///     Exchanges a valid refresh token for a new access token and a new refresh token.
    /// </summary>
    /// <remarks>
    ///     This endpoint permits anonymous access. The refresh token comes from the
    ///     <c>X-Refresh-Token</c> header and not from the body. The endpoint returns 200 OK with
    ///     the tokens. It returns 400 Bad Request if the header is absent, or 401 Unauthorized if
    ///     the token is invalid or expired.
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
    ///     Returns 200 OK with the new username, or 409 Conflict if a different account uses it.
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
    ///     Returns 200 OK with the new email address, or 409 Conflict if a different account uses
    ///     it. The new address is not confirmed. To confirm it, use <c>POST
    ///     /api/auth/confirm/resend</c>.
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
    ///     Returns 200 OK, or 401 Unauthorized if <c>CurrentPassword</c> is incorrect.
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
    ///     Updates the first name, last name and date of birth of the authenticated user.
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

    /// <summary>Deletes the account of the authenticated user permanently.</summary>
    /// <remarks>
    ///     Returns 200 OK, or 409 Conflict if the account has posts, comments or photos.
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
