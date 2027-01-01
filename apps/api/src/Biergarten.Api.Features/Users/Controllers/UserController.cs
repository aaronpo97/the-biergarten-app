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

/// <summary>Provides HTTP endpoints for reading user accounts and following users.</summary>
/// <remarks>
///     Requests require JWT authentication unless the endpoint allows anonymous access. Only
///     <see cref="GetAuthenticated" /> can return <c>Email</c> or <c>DateOfBirth</c>, because it
///     returns the account of the caller.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "JWT")]
public class UserController(IMediator mediator) : ControllerBase
{
    /// <summary>Gets one page of public profiles, newest account first.</summary>
    /// <param name="limit">The value <see langword="null" /> means no limit.</param>
    /// <param name="offset">The value <see langword="null" /> means zero.</param>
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

    /// <summary>Gets the user account of the authenticated caller.</summary>
    /// <exception cref="NotFoundException">
    ///     Thrown when the account of the caller does not exist. The API returns HTTP 404.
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

    /// <summary>Gets the public profile of a user account.</summary>
    /// <remarks>
    ///     This endpoint permits anonymous access. The response does not contain <c>Email</c> or
    ///     <c>DateOfBirth</c>.
    /// </remarks>
    /// <exception cref="NotFoundException">
    ///     Thrown when the user account does not exist. The API returns HTTP 404.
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

    /// <summary>Makes the authenticated user follow a different user.</summary>
    /// <returns>
    ///     <c>204 No Content</c>, also when the follow already exists. The response is <c>400 Bad
    ///     Request</c> if the caller is the target, or <c>404 Not Found</c> if the target does not
    ///     exist.
    /// </returns>
    [HttpPut("{id:guid}/follow")]
    public async Task<IActionResult> Follow(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new FollowUserCommand(User.GetAuthenticatedUserId(), id),
            cancellationToken
        );
        return NoContent();
    }

    /// <summary>Removes a follow of the authenticated user.</summary>
    /// <returns><c>204 No Content</c>, also when the follow does not exist.</returns>
    [HttpDelete("{id:guid}/follow")]
    public async Task<IActionResult> Unfollow(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new UnfollowUserCommand(User.GetAuthenticatedUserId(), id),
            cancellationToken
        );
        return NoContent();
    }

    /// <summary>Returns whether the authenticated user follows the specified user.</summary>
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

    /// <summary>
    ///     Returns one page of the users that an account follows, newest follow first.
    /// </summary>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    /// <param name="limit">
    ///     Sets the page size, from 1 to 100. The value <see langword="null" /> means 50. The
    ///     endpoint changes a value out of this range to the nearest limit.
    /// </param>
    /// <param name="offset">
    ///     Skips this many users. The value <see langword="null" /> means none.
    /// </param>
    /// <exception cref="NotFoundException">
    ///     Thrown when the user account does not exist. The API returns HTTP 404.
    /// </exception>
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
