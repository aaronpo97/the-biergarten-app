using Biergarten.Api.Features.Beers.Commands.CreateBeer;
using Biergarten.Api.Features.Beers.Commands.CreateBeerComment;
using Biergarten.Api.Features.Beers.Commands.DeleteBeer;
using Biergarten.Api.Features.Beers.Commands.LikeBeer;
using Biergarten.Api.Features.Beers.Commands.RemoveBeerRating;
using Biergarten.Api.Features.Beers.Commands.SubmitBeerRating;
using Biergarten.Api.Features.Beers.Commands.UnlikeBeer;
using Biergarten.Api.Features.Beers.Commands.UpdateBeer;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Queries.GetAllBeers;
using Biergarten.Api.Features.Beers.Queries.GetBeerById;
using Biergarten.Api.Features.Beers.Queries.GetBeerComments;
using Biergarten.Api.Features.Beers.Queries.GetBreweryBeers;
using Biergarten.Api.Features.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Beers.Controllers;

/// <summary>
///     Provides HTTP endpoints for reading and managing beer posts.
/// </summary>
/// <remarks>
///     Requests require JWT authentication unless the endpoint allows anonymous access.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "JWT")]
public class BeerController(IMediator mediator) : ControllerBase
{
    /// <summary>
    ///     Returns the beer post identified by <paramref name="id" />.
    /// </summary>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    /// <returns>
    ///     A successful response containing the post, or <c>404 Not Found</c> when it is absent.
    /// </returns>
    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ResponseBody<BeerDto>>> GetById(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        BeerDto? beer = await mediator.Send(
            new GetBeerByIdQuery(id, User.GetAuthenticatedUserIdOrNull()),
            cancellationToken
        );
        if (beer is null)
            return NotFound(new ResponseBody { Message = $"Beer with ID {id} not found." });

        return Ok(
            new ResponseBody<BeerDto> { Message = "Beer retrieved successfully.", Payload = beer }
        );
    }

    /// <summary>
    ///     Returns one page of the beer posts of all breweries, newest first.
    /// </summary>
    /// <param name="limit">
    ///     Sets the page size, from 1 to 100. The value <see langword="null" /> means 50.
    /// </param>
    /// <param name="offset">
    ///     Skips this many posts. The value <see langword="null" /> means none.
    /// </param>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<ResponseBody<IEnumerable<BeerDto>>>> GetAll(
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BeerDto> beers = await mediator.Send(
            new GetAllBeersQuery(limit, offset, User.GetAuthenticatedUserIdOrNull()),
            cancellationToken
        );
        return Ok(
            new ResponseBody<IEnumerable<BeerDto>>
            {
                Message = "Beers retrieved successfully.",
                Payload = beers,
            }
        );
    }

    /// <summary>
    ///     Returns one page of the beer posts of one brewery, newest first.
    /// </summary>
    /// <param name="limit">
    ///     Sets the page size, from 1 to 100. The value <see langword="null" /> means 50.
    /// </param>
    /// <param name="offset">
    ///     Skips this many posts. The value <see langword="null" /> means none.
    /// </param>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    /// <returns>
    ///     A successful response containing the page, or <c>404 Not Found</c> when the brewery does
    ///     not exist.
    /// </returns>
    [AllowAnonymous]
    [HttpGet("/api/brewery/{breweryId:guid}/beers")]
    public async Task<ActionResult<ResponseBody<IEnumerable<BeerDto>>>> GetByBrewery(
        Guid breweryId,
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BeerDto> beers = await mediator.Send(
            new GetBreweryBeersQuery(breweryId, limit, offset, User.GetAuthenticatedUserIdOrNull()),
            cancellationToken
        );
        return Ok(
            new ResponseBody<IEnumerable<BeerDto>>
            {
                Message = "Beers retrieved successfully.",
                Payload = beers,
            }
        );
    }

    /// <summary>
    ///     Creates a beer post for the authenticated user.
    /// </summary>
    /// <returns>A <c>201 Created</c> response containing the new post.</returns>
    [HttpPost]
    public async Task<ActionResult<ResponseBody<BeerDto>>> Create(
        [FromBody] CreateBeerRequest request,
        CancellationToken cancellationToken
    )
    {
        BeerDto beer = await mediator.Send(
            new CreateBeerCommand(
                User.GetAuthenticatedUserId(),
                request.Name,
                request.Description,
                request.Abv,
                request.Ibu,
                request.BreweryPostId,
                request.BeerStyleId
            ),
            cancellationToken
        );
        return Created(
            $"/api/beer/{beer.BeerPostId}",
            new ResponseBody<BeerDto> { Message = "Beer created successfully.", Payload = beer }
        );
    }

    /// <summary>
    ///     Updates a beer post owned by the authenticated user.
    /// </summary>
    /// <param name="id">
    ///     Must equal the beer post identifier in <paramref name="request" />.
    /// </param>
    /// <returns>
    ///     A successful response with the updated post. The response is an error for an invalid ID,
    ///     a missing resource, a caller who does not own the post, or an old row version.
    /// </returns>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ResponseBody<BeerDto>>> Update(
        Guid id,
        [FromBody] UpdateBeerRequest request,
        CancellationToken cancellationToken
    )
    {
        if (request.BeerPostId != id)
            return BadRequest(new ResponseBody { Message = "Route ID does not match payload ID." });

        BeerDto beer = await mediator.Send(
            new UpdateBeerCommand(
                request.BeerPostId,
                User.GetAuthenticatedUserId(),
                request.RowVersion,
                request.Name,
                request.Description,
                request.Abv,
                request.Ibu,
                request.BeerStyleId
            ),
            cancellationToken
        );

        return Ok(
            new ResponseBody<BeerDto> { Message = "Beer updated successfully.", Payload = beer }
        );
    }

    /// <summary>
    ///     Deletes a beer post owned by the authenticated user.
    /// </summary>
    /// <returns>
    ///     A confirmation response, <c>403 Forbidden</c> if the caller does not own the post, or
    ///     <c>404 Not Found</c> if the post is absent.
    /// </returns>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ResponseBody>> Delete(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        await mediator.Send(
            new DeleteBeerCommand(id, User.GetAuthenticatedUserId()),
            cancellationToken
        );
        return Ok(new ResponseBody { Message = "Beer deleted successfully." });
    }

    /// <summary>Records the rating of the authenticated user for a beer post.</summary>
    /// <remarks>A new rating replaces the previous one.</remarks>
    /// <returns><c>204 No Content</c>, or <c>404 Not Found</c> if the post is absent.</returns>
    [HttpPut("{id:guid}/rating")]
    public async Task<IActionResult> SubmitRating(
        Guid id,
        [FromBody] SubmitBeerRatingRequest request,
        CancellationToken cancellationToken
    )
    {
        await mediator.Send(
            new SubmitBeerRatingCommand(id, User.GetAuthenticatedUserId(), request.Rating),
            cancellationToken
        );
        return NoContent();
    }

    /// <summary>
    ///     Removes the authenticated user's rating for a beer post.
    /// </summary>
    /// <returns>
    ///     <c>204 No Content</c>, also when the user has no rating, or <c>404 Not Found</c> if the
    ///     post is absent.
    /// </returns>
    [HttpDelete("{id:guid}/rating")]
    public async Task<IActionResult> RemoveRating(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new RemoveBeerRatingCommand(id, User.GetAuthenticatedUserId()),
            cancellationToken
        );
        return NoContent();
    }

    /// <summary>
    ///     Returns one page of the comments on a beer post, newest first.
    /// </summary>
    /// <param name="limit">
    ///     Sets the page size, from 1 to 100. The value <see langword="null" /> means 50.
    /// </param>
    /// <param name="offset">
    ///     Skips this many comments. The value <see langword="null" /> means none.
    /// </param>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    /// <returns>
    ///     A successful response containing the page, or <c>404 Not Found</c> when the post does
    ///     not exist.
    /// </returns>
    [AllowAnonymous]
    [HttpGet("{id:guid}/comments")]
    public async Task<ActionResult<ResponseBody<IEnumerable<BeerCommentDto>>>> GetComments(
        Guid id,
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BeerCommentDto> comments = await mediator.Send(
            new GetBeerCommentsQuery(id, limit, offset),
            cancellationToken
        );
        return Ok(
            new ResponseBody<IEnumerable<BeerCommentDto>>
            {
                Message = "Comments retrieved successfully.",
                Payload = comments,
            }
        );
    }

    /// <summary>
    ///     Adds the authenticated user's comment to a beer post.
    /// </summary>
    /// <returns>
    ///     A <c>201 Created</c> response containing the new comment, or <c>404 Not Found</c> if the
    ///     post is absent.
    /// </returns>
    [HttpPost("{id:guid}/comments")]
    public async Task<ActionResult<ResponseBody<BeerCommentDto>>> CreateComment(
        Guid id,
        [FromBody] CreateBeerCommentRequest request,
        CancellationToken cancellationToken
    )
    {
        BeerCommentDto comment = await mediator.Send(
            new CreateBeerCommentCommand(id, User.GetAuthenticatedUserId(), request.Comment),
            cancellationToken
        );
        return Created(
            $"/api/beer/{id}/comments",
            new ResponseBody<BeerCommentDto>
            {
                Message = "Comment created successfully.",
                Payload = comment,
            }
        );
    }

    /// <summary>
    ///     Records the authenticated user's like of a beer post.
    /// </summary>
    /// <returns>
    ///     <c>204 No Content</c>, also when the user already likes the post, or <c>404 Not
    ///     Found</c> if the post is absent.
    /// </returns>
    [HttpPut("{id:guid}/like")]
    public async Task<IActionResult> Like(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new LikeBeerCommand(id, User.GetAuthenticatedUserId()),
            cancellationToken
        );
        return NoContent();
    }

    /// <summary>
    ///     Removes the authenticated user's like of a beer post.
    /// </summary>
    /// <returns>
    ///     <c>204 No Content</c>, also when the user has no like, or <c>404 Not Found</c> if the
    ///     post is absent.
    /// </returns>
    [HttpDelete("{id:guid}/like")]
    public async Task<IActionResult> Unlike(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new UnlikeBeerCommand(id, User.GetAuthenticatedUserId()),
            cancellationToken
        );
        return NoContent();
    }
}
