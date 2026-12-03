using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Tests.Beers;

/// <summary>
///     Builds beer posts in the shape that <c>BeerRepository</c> returns them.
/// </summary>
internal static class BeerFixtures
{
    public static BeerPost LoadedBeer(Guid? beerPostId = null, string name = "Test Lager")
    {
        Guid breweryId = Guid.NewGuid();
        Guid styleId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();

        return new BeerPost
        {
            BeerPostId = beerPostId ?? Guid.NewGuid(),
            Name = name,
            Description = "A crisp lager.",
            Abv = 4.8m,
            Ibu = 22,
            PostedById = userId,
            PostedBy = new UserAccount { UserAccountId = userId, Username = "brewer" },
            BrewedById = breweryId,
            BrewedBy = new BreweryPost { BreweryPostId = breweryId, BreweryName = "Test Brewery" },
            BeerStyleId = styleId,
            BeerStyle = new BeerStyle { BeerStyleId = styleId, BeerStyleName = "Helles" },
            CreatedAt = DateTime.UtcNow,
        };
    }
}
