using Biergarten.Api.Features.Common;
using Biergarten.Api.Features.Locations.Dtos;
using Biergarten.Api.Features.Locations.Queries.GetAllCities;
using Biergarten.Api.Features.Locations.Queries.GetCityById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Locations.Controllers;

/// <summary>Provides HTTP endpoints for reading cities.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "JWT")]
public class CityController(IMediator mediator) : ControllerBase
{
    /// <summary>Returns one city.</summary>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    /// <returns>
    ///     A successful response with the city, or <c>404 Not Found</c> when it does not exist.
    /// </returns>
    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ResponseBody<CityDto>>> GetById(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        CityDto? city = await mediator.Send(new GetCityByIdQuery(id), cancellationToken);
        if (city is null)
            return NotFound(new ResponseBody { Message = $"City with ID {id} not found." });

        return Ok(
            new ResponseBody<CityDto> { Message = "City retrieved successfully.", Payload = city }
        );
    }

    /// <summary>Returns cities ordered by name.</summary>
    /// <remarks>This endpoint permits anonymous access.</remarks>
    /// <param name="limit">
    ///     Limits the number of cities. The value <see langword="null" /> means no limit.
    /// </param>
    /// <param name="offset">
    ///     Skips this many cities. The value <see langword="null" /> means none.
    /// </param>
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<ResponseBody<IEnumerable<CityDto>>>> GetAll(
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<CityDto> cities = await mediator.Send(
            new GetAllCitiesQuery(limit, offset),
            cancellationToken
        );
        return Ok(
            new ResponseBody<IEnumerable<CityDto>>
            {
                Message = "Cities retrieved successfully.",
                Payload = cities,
            }
        );
    }
}
