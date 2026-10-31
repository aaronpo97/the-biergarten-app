using MediatR;

namespace Features.Breweries.Queries.GetBreweryCount;

public record GetBreweryCountQuery : IRequest<int>;
