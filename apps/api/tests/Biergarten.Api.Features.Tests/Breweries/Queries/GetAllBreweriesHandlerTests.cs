using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Queries.GetAllBreweries;
using Biergarten.Api.Features.Breweries.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Queries;

public class GetAllBreweriesHandlerTests
{
    private readonly GetAllBreweriesHandler _handler;
    private readonly Mock<IBreweryListRepository> _repoMock = new();

    public GetAllBreweriesHandlerTests()
    {
        _handler = new GetAllBreweriesHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_PassesLimitAndOffset_ToRepository()
    {
        _repoMock.Setup(r => r.GetAllAsync(10, 5)).ReturnsAsync(Array.Empty<BreweryPost>());

        IEnumerable<BreweryDto> result = await _handler.Handle(
            new GetAllBreweriesQuery(10, 5),
            CancellationToken.None
        );

        result.Should().BeEmpty();
        _repoMock.Verify(r => r.GetAllAsync(10, 5), Times.Once);
    }

    [Fact]
    public async Task Handle_ReturnsAllBreweries_FromRepository()
    {
        BreweryPost[] breweries = new[]
        {
            new BreweryPost { BreweryPostId = Guid.NewGuid(), BreweryName = "A" },
            new BreweryPost { BreweryPostId = Guid.NewGuid(), BreweryName = "B" },
        };
        _repoMock.Setup(r => r.GetAllAsync(null, null)).ReturnsAsync(breweries);

        IEnumerable<BreweryDto> result = await _handler.Handle(
            new GetAllBreweriesQuery(null, null),
            CancellationToken.None
        );

        result
            .Select(b => b.BreweryPostId)
            .Should()
            .BeEquivalentTo(breweries.Select(b => b.BreweryPostId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public async Task Handle_ReturnsTheBeerCount_OfEachBrewery(int beerCount)
    {
        _repoMock
            .Setup(r => r.GetAllAsync(null, null))
            .ReturnsAsync([
                new BreweryPost { BreweryPostId = Guid.NewGuid(), BeerCount = beerCount },
            ]);

        IEnumerable<BreweryDto> result = await _handler.Handle(
            new GetAllBreweriesQuery(null, null),
            CancellationToken.None
        );

        result.Should().ContainSingle().Which.BeerCount.Should().Be(beerCount);
    }
}
