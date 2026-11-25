using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetBreweryCount;

public record GetBreweryCountQuery : IRequest<int>;
