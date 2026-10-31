using Features.Breweries.Repository;
using MediatR;

namespace Features.Breweries.Queries.GetBreweryCount;

public class GetBreweryCountHandler(IBreweryRepository repository)
    : IRequestHandler<GetBreweryCountQuery, int>
{
    public Task<int> Handle(GetBreweryCountQuery request, CancellationToken cancellationToken) =>
        repository.GetCountAsync(cancellationToken);
}
