using Biergarten.Api.Features.Beers.Commands.CreateBeer;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Beers.Controllers;

/// <summary>
///     Provides HTTP endpoints for managing beer posts.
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
}
