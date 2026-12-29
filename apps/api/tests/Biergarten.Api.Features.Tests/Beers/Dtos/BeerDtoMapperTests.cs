using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Dtos;

namespace Biergarten.Api.Features.Tests.Beers.Dtos;

public class BeerDtoMapperTests
{
    [Fact]
    public void ToDto_MapsBreweryAndStyle_WhenBreweryHasNoLocation()
    {
        BeerPost beer = BeerFixtures.LoadedBeer();

        BeerDto dto = beer.ToDto();

        dto.BeerPostId.Should().Be(beer.BeerPostId);
        dto.Name.Should().Be(beer.Name);
        dto.Abv.Should().Be(4.8m);
        dto.Ibu.Should().Be(22);
        dto.PostedByUsername.Should().Be("brewer");
        dto.Brewery.Should()
            .Be(new BeerBreweryDto(beer.BrewedById, "Test Brewery", null, null, null));
        dto.Style.Should().Be(new BeerStyleSummaryDto(beer.BeerStyleId, "Helles"));
        dto.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void ToDto_MapsBreweryPlace_WhenBreweryHasLocation()
    {
        BeerPost beer = BeerFixtures.LoadedBeer();
        beer.BrewedBy!.Location = new BreweryPostLocation
        {
            City = new City
            {
                CityName = "Bamberg",
                StateProvince = new StateProvince
                {
                    StateProvinceName = "Bavaria",
                    Country = new Country { CountryName = "Germany" },
                },
            },
        };

        BeerDto dto = beer.ToDto();

        dto.Brewery.CityName.Should().Be("Bamberg");
        dto.Brewery.StateProvinceName.Should().Be("Bavaria");
        dto.Brewery.CountryName.Should().Be("Germany");
    }

    [Fact]
    public void ToDto_MapsNullRequesterFields_ForAnAnonymousRead()
    {
        BeerPost beer = BeerFixtures.LoadedBeer();

        BeerDto dto = beer.ToDto();

        dto.AverageRating.Should().BeNull();
        dto.RatingCount.Should().Be(0);
        dto.YourRating.Should().BeNull();
        dto.LikeCount.Should().Be(0);
        dto.YouLiked.Should().BeNull();
    }

    [Fact]
    public void ToDto_Throws_WhenBreweryIsNotLoaded()
    {
        BeerPost beer = BeerFixtures.LoadedBeer();
        beer.BrewedBy = null;

        Action act = () => beer.ToDto();

        act.Should().Throw<InvariantViolationException>().WithMessage("*has no brewery loaded*");
    }

    [Fact]
    public void ToDto_Throws_WhenPosterIsNotLoaded()
    {
        BeerPost beer = BeerFixtures.LoadedBeer();
        beer.PostedBy = null;

        Action act = () => beer.ToDto();

        act.Should().Throw<InvariantViolationException>().WithMessage("*has no poster loaded*");
    }

    [Fact]
    public void ToDto_Throws_WhenStyleIsNotLoaded()
    {
        BeerPost beer = BeerFixtures.LoadedBeer();
        beer.BeerStyle = null;

        Action act = () => beer.ToDto();

        act.Should().Throw<InvariantViolationException>().WithMessage("*has no style loaded*");
    }
}
