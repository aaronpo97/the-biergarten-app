using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;
using Biergarten.Api.Features.Users.Commands.Follows.FollowUser;
using Biergarten.Api.Features.Users.Commands.Follows.UnfollowUser;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Queries.GetAllUsers;
using Biergarten.Api.Features.Users.Queries.GetFollowing;
using Biergarten.Api.Features.Users.Queries.GetFollowStatus;
using Biergarten.Api.Features.Users.Queries.GetPublicUserProfileById;
using Biergarten.Api.Features.Users.Queries.GetUserById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Users.Controllers;

/// <summary>
///     Exposes read endpoints for user accounts.
/// </summary>
/// <remarks>
///     Every endpoint requires <c>[Authorize(AuthenticationSchemes = "JWT")]</c> except
///     <see cref="GetPublicProfile" /> and <see cref="GetFollowing" />, both of which are
///     <see cref="AllowAnonymousAttribute" /> since they only return allowlisted DTOs.
///     <see cref="GetAuthenticated" /> serves the caller's own account, taken from the access
///     token. None of <see cref="GetAll" />, <see cref="GetPublicProfile" /> or
///     <see cref="GetFollowing" /> may expose another user's <c>Email</c> or <c>DateOfBirth</c>.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "JWT")]
public class UserController(IMediator mediator) : ControllerBase
{
    /// <summary>
    ///    Gets a page of user accounts' public profiles, ordered by creation date descending.
    /// </summary>
    /// <param name="limit"><c>null</c> for no limit.</param>
    /// <param name="offset"><c>null</c> for no offset.</param>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PublicUserProfileDto>>> GetAll(
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<PublicUserProfileDto> users = await mediator.Send(
            new GetAllUsersQuery(limit, offset),
            cancellationToken
        );
        return Ok(users);
    }

    /// <summary>Gets the authenticated caller's own user account.</summary>
    /// <exception cref="NotFoundException">
    /// Thrown when no user account exists for the caller's ID, resulting in a 404 response.
    /// </exception>
    [HttpGet("authenticated")]
    public async Task<ActionResult<UserAccountDto>> GetAuthenticated(
        CancellationToken cancellationToken
    )
    {
        UserAccountDto user = await mediator.Send(
            new GetUserByIdQuery(User.GetAuthenticatedUserId()),
            cancellationToken
        );
        return Ok(user);
    }

    /// <summary>Gets the public profile for the user account with the given ID.</summary>
    /// <remarks>
    /// This endpoint is anonymous-accessible and requires no ownership. Anyone can view any
    /// account's public profile. The response includes only fields that are safe to show publicly.
    /// Unlike <see cref="GetAuthenticated"/>, it never includes <c>Email</c> or <c>DateOfBirth</c>.
    /// </remarks>
    /// <exception cref="NotFoundException">
    /// Thrown when no user account exists with the given ID. The API returns HTTP status 404.
    /// </exception>
    [HttpGet("{id:guid}/profile")]
    [AllowAnonymous]
    public async Task<ActionResult<PublicUserProfileDto>> GetPublicProfile(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        PublicUserProfileDto profile = await mediator.Send(
            new GetPublicUserProfileByIdQuery(id),
            cancellationToken
        );
        return Ok(profile);
    }

    [HttpPut("{id:guid}/follow")]
    public async Task<IActionResult> Follow(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new FollowUserCommand(User.GetAuthenticatedUserId(), id),
            cancellationToken
        );
        return NoContent();
    }

    [HttpDelete("{id:guid}/follow")]
    public async Task<IActionResult> Unfollow(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new UnfollowUserCommand(User.GetAuthenticatedUserId(), id),
            cancellationToken
        );
        return NoContent();
    }

    [HttpGet("{id:guid}/follow-status")]
    public async Task<ActionResult<FollowStatusDto>> GetFollowStatus(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        FollowStatusDto status = await mediator.Send(
            new GetFollowStatusQuery(User.GetAuthenticatedUserId(), id),
            cancellationToken
        );
        return Ok(status);
    }

    [HttpGet("{id:guid}/following")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<FollowedUserDto>>> GetFollowing(
        Guid id,
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<FollowedUserDto> following = await mediator.Send(
            new GetFollowingQuery(id, limit, offset),
            cancellationToken
        );
        return Ok(following);
    }
}
