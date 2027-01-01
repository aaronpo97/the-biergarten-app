using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Queries.GetAllBeerStyles;
using Biergarten.Api.Features.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Beers.Controllers;

/// <summary>
///     Provides HTTP endpoints for reading beer styles.
/// </summary>
/// <remarks>
///     The route is explicit because <c>api/[controller]</c> gives <c>/api/beerstyle</c>.
/// </remarks>
[ApiController]
[Route("api/beer-style")]
[AllowAnonymous]
public class BeerStyleController(IMediator mediator) : ControllerBase
{
    /// <summary>
    ///     Returns beer styles ordered by name.
    /// </summary>
    /// <param name="limit">
    ///     Limits the number of returned styles. The value <see langword="null" /> means no limit.
    /// </param>
    /// <param name="offset">
    ///     Skips this many styles. The value <see langword="null" /> means none.
    /// </param>
    [HttpGet]
    public async Task<ActionResult<ResponseBody<IEnumerable<BeerStyleDto>>>> GetAll(
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BeerStyleDto> styles = await mediator.Send(
            new GetAllBeerStylesQuery(limit, offset),
            cancellationToken
        );
        return Ok(
            new ResponseBody<IEnumerable<BeerStyleDto>>
            {
                Message = "Beer styles retrieved successfully.",
                Payload = styles,
            }
        );
    }
}
