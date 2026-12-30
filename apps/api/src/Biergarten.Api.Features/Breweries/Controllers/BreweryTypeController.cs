using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Queries.GetAllBreweryTypes;
using Biergarten.Api.Features.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Breweries.Controllers;

/// <summary>
///     Provides HTTP endpoints for reading brewery types.
/// </summary>
/// <remarks>
///     The route is explicit because <c>api/[controller]</c> gives <c>/api/brewerytype</c>.
/// </remarks>
[ApiController]
[Route("api/brewery-type")]
[AllowAnonymous]
public class BreweryTypeController(IMediator mediator) : ControllerBase
{
    /// <summary>
    ///     Returns every brewery type, ordered by description.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ResponseBody<IEnumerable<BreweryTypeDto>>>> GetAll(
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BreweryTypeDto> types = await mediator.Send(
            new GetAllBreweryTypesQuery(),
            cancellationToken
        );
        return Ok(
            new ResponseBody<IEnumerable<BreweryTypeDto>>
            {
                Message = "Brewery types retrieved successfully.",
                Payload = types,
            }
        );
    }
}
