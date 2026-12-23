using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetBreweryCount;

public class GetBreweryCountHandler(IBreweryListRepository repository)
    : IRequestHandler<GetBreweryCountQuery, int>
{
    public Task<int> Handle(GetBreweryCountQuery request, CancellationToken cancellationToken) =>
        repository.GetCountAsync(cancellationToken);
}
