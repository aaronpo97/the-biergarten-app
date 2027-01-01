using Biergarten.Api.Features.Breweries.Commands.CreateBrewery;
using Biergarten.Api.Features.Breweries.Commands.DeleteBrewery;
using Biergarten.Api.Features.Breweries.Commands.SubmitBreweryRating;
using Biergarten.Api.Features.Breweries.Commands.UpdateBrewery;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Queries.GetAllBreweries;
using Biergarten.Api.Features.Breweries.Queries.GetBreweryById;
using Biergarten.Api.Features.Breweries.Queries.GetBreweryCount;
using Biergarten.Api.Features.Breweries.Queries.GetBreweryLocations;
using Biergarten.Api.Features.Breweries.Queries.GetBreweryLocationsWithinRange;
using Biergarten.Api.Features.Breweries.Queries.GetFeaturedBrewery;
using Biergarten.Api.Features.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Breweries.Controllers;

/// <summary>
///     Provides HTTP endpoints for reading and managing brewery posts.
/// </summary>
/// <remarks>
///     Requests require JWT authentication unless the endpoint allows anonymous access.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "JWT")]
public class BreweryController(IMediator mediator) : ControllerBase
{
    /// <summary>
    ///     Returns the brewery post identified by <paramref name="id" />.
    /// </summary>
    /// <remarks>
    ///     This endpoint permits anonymous access. For an authenticated caller, the response
    ///     contains the rating of that caller.
    /// </remarks>
    /// <returns>
    ///     A successful response containing the post, or <c>404 Not Found</c> when it is absent.
    /// </returns>
    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ResponseBody<BreweryDto>>> GetById(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        BreweryDto? brewery = await mediator.Send(
            new GetBreweryByIdQuery(id, User.GetAuthenticatedUserIdOrNull()),
            cancellationToken
        );
        if (brewery is null)
            return NotFound(new ResponseBody { Message = $"Brewery with ID {id} not found." });

        return Ok(
            new ResponseBody<BreweryDto>
            {
                Message = "Brewery retrieved successfully.",
                Payload = brewery,
            }
        );
    }

    /// <summary>
    ///     Returns brewery posts in reverse chronological order.
    /// </summary>
    /// <param name="limit">
    ///     Limits the number of returned posts. The value <see langword="null" /> means no limit.
    /// </param>
    /// <param name="offset">
    ///     Skips this many posts. The value <see langword="null" /> means none.
    /// </param>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<ResponseBody<IEnumerable<BreweryDto>>>> GetAll(
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BreweryDto> breweries = await mediator.Send(
            new GetAllBreweriesQuery(limit, offset),
            cancellationToken
        );
        return Ok(
            new ResponseBody<IEnumerable<BreweryDto>>
            {
                Message = "Breweries retrieved successfully.",
                Payload = breweries,
            }
        );
    }

    /// <summary>
    ///     Returns the brewery post that is featured now.
    /// </summary>
    /// <remarks>
    ///     This endpoint permits anonymous access. When no window covers the current UTC time, the
    ///     response contains the newest brewery post. For an authenticated caller, the response
    ///     contains the rating of that caller.
    /// </remarks>
    /// <returns>
    ///     A successful response with the post. The payload is <see langword="null" /> when no
    ///     brewery posts exist.
    /// </returns>
    [AllowAnonymous]
    [HttpGet("featured")]
    public async Task<ActionResult<ResponseBody<BreweryDto?>>> GetFeatured(
        CancellationToken cancellationToken
    )
    {
        BreweryDto? brewery = await mediator.Send(
            new GetFeaturedBreweryQuery(User.GetAuthenticatedUserIdOrNull()),
            cancellationToken
        );

        return Ok(
            new ResponseBody<BreweryDto?>
            {
                Message = brewery is null
                    ? "No brewery posts exist."
                    : "Featured brewery retrieved successfully.",
                Payload = brewery,
            }
        );
    }

    /// <summary>
    ///     Returns the total number of brewery posts.
    /// </summary>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    [AllowAnonymous]
    [HttpGet("count")]
    public async Task<ActionResult<ResponseBody<int>>> GetCount(CancellationToken cancellationToken)
    {
        int count = await mediator.Send(new GetBreweryCountQuery(), cancellationToken);
        return Ok(
            new ResponseBody<int>
            {
                Message = "Brewery count retrieved successfully.",
                Payload = count,
            }
        );
    }

    /// <summary>
    ///     Returns all brewery posts with an associated location.
    /// </summary>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    [AllowAnonymous]
    [HttpGet("locations")]
    public async Task<ActionResult<ResponseBody<IEnumerable<BreweryWithLocationDto>>>> GetLocations(
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BreweryWithLocationDto> breweries = await mediator.Send(
            new GetBreweryLocationsQuery(),
            cancellationToken
        );
        return Ok(
            new ResponseBody<IEnumerable<BreweryWithLocationDto>>
            {
                Message = "Brewery locations retrieved successfully.",
                Payload = breweries,
            }
        );
    }

    /// <summary>
    ///     Returns located brewery posts within the requested radius, ordered by proximity.
    /// </summary>
    /// <param name="latitude">
    ///     Identifies the origin latitude in decimal degrees.
    /// </param>
    /// <param name="longitude">
    ///     Identifies the origin longitude in decimal degrees.
    /// </param>
    /// <param name="rangeInMetres">
    ///     Sets the maximum distance from the origin in metres.
    /// </param>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    [AllowAnonymous]
    [HttpGet("locations/nearby")]
    public async Task<
        ActionResult<ResponseBody<IEnumerable<BreweryWithLocationDto>>>
    > GetLocationsWithinRange(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double rangeInMetres,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BreweryWithLocationDto> breweries = await mediator.Send(
            new GetBreweryLocationsWithinRangeQuery(latitude, longitude, rangeInMetres),
            cancellationToken
        );
        return Ok(
            new ResponseBody<IEnumerable<BreweryWithLocationDto>>
            {
                Message = "Brewery locations retrieved successfully.",
                Payload = breweries,
            }
        );
    }

    /// <summary>
    ///     Creates a brewery post for the authenticated user.
    /// </summary>
    /// <returns>A <c>201 Created</c> response containing the new post.</returns>
    [HttpPost]
    public async Task<ActionResult<ResponseBody<BreweryDto>>> Create(
        [FromBody] CreateBreweryRequest request,
        CancellationToken cancellationToken
    )
    {
        BreweryDto brewery = await mediator.Send(
            new CreateBreweryCommand(
                User.GetAuthenticatedUserId(),
                request.BreweryName,
                request.Description,
                request.Location,
                request.FoundedYear,
                request.BreweryTypeId,
                request.Website
            ),
            cancellationToken
        );
        return Created(
            $"/api/brewery/{brewery.BreweryPostId}",
            new ResponseBody<BreweryDto>
            {
                Message = "Brewery created successfully.",
                Payload = brewery,
            }
        );
    }

    /// <summary>
    ///     Updates a brewery post owned by the authenticated user.
    /// </summary>
    /// <param name="id">
    ///     Must equal the brewery post identifier in <paramref name="request" />.
    /// </param>
    /// <returns>
    ///     A successful response with the updated post. The response is an error for an invalid ID,
    ///     a missing resource, a caller who does not own the post, or an old row version.
    /// </returns>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ResponseBody<BreweryDto>>> Update(
        Guid id,
        [FromBody] UpdateBreweryRequest request,
        CancellationToken cancellationToken
    )
    {
        if (request.BreweryPostId != id)
            return BadRequest(new ResponseBody { Message = "Route ID does not match payload ID." });

        BreweryDto breweryUpdated = await mediator.Send(
            new UpdateBreweryCommand(
                request.BreweryPostId,
                User.GetAuthenticatedUserId(),
                request.RowVersion,
                request.BreweryName,
                request.Description,
                request.Location,
                request.FoundedYear,
                request.BreweryTypeId,
                request.Website
            ),
            cancellationToken
        );

        return Ok(
            new ResponseBody<BreweryDto>
            {
                Message = "Brewery updated successfully.",
                Payload = breweryUpdated,
            }
        );
    }

    /// <summary>
    ///     Deletes a brewery post owned by the authenticated user.
    /// </summary>
    /// <returns>
    ///     A confirmation response, or <c>404 Not Found</c> if the post is absent. The response is
    ///     <c>403 Forbidden</c> if the caller does not own the post. The response is <c>409
    ///     Conflict</c> if beer posts refer to the brewery.
    /// </returns>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ResponseBody>> Delete(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        await mediator.Send(
            new DeleteBreweryCommand(id, User.GetAuthenticatedUserId()),
            cancellationToken
        );
        return Ok(new ResponseBody { Message = "Brewery deleted successfully." });
    }

    /// <summary>Records the rating of the authenticated user for a brewery post.</summary>
    /// <remarks>A new rating replaces the previous one.</remarks>
    [HttpPut("{id:guid}/rating")]
    public async Task<IActionResult> SubmitRating(
        Guid id,
        [FromBody] SubmitBreweryRatingRequest request,
        CancellationToken cancellationToken
    )
    {
        await mediator.Send(
            new SubmitBreweryRatingCommand(id, User.GetAuthenticatedUserId(), request.Rating),
            cancellationToken
        );
        return NoContent();
    }
}
