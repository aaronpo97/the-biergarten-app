using Biergarten.Api.Features.Breweries.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetAllBreweryTypes;

/// <summary>
///     Requests every brewery type.
/// </summary>
public record GetAllBreweryTypesQuery : IRequest<IEnumerable<BreweryTypeDto>>;
