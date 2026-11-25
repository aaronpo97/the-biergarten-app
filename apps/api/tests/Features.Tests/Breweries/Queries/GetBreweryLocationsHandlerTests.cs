using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Features.Breweries.Dtos;
using Features.Breweries.Queries.GetBreweryLocations;
using Features.Breweries.Repository;
using Moq;

namespace Features.Tests.Breweries.Queries;

public class GetBreweryLocationsHandlerTests
{
    private readonly GetBreweryLocationsHandler _handler;
    private readonly Mock<IBreweryRepository> _repoMock = new();

    public GetBreweryLocationsHandlerTests()
    {
        _handler = new GetBreweryLocationsHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsEmpty_WhenNoBreweriesHaveALocation()
    {
        _repoMock.Setup(r => r.GetAllLocations()).ReturnsAsync(Array.Empty<BreweryPost>());

        IEnumerable<BreweryWithLocationDto> result = await _handler.Handle(
            new GetBreweryLocationsQuery(),
            CancellationToken.None
        );

        result.Should().BeEmpty();
        _repoMock.Verify(r => r.GetAllLocations(), Times.Once);
    }

    [Fact]
    public async Task Handle_ReturnsAllLocatedBreweries_FromRepository()
    {
        BreweryPost[] breweries =
        [
            new() { BreweryPostId = Guid.NewGuid(), BreweryName = "A" },
            new() { BreweryPostId = Guid.NewGuid(), BreweryName = "B" },
        ];
        _repoMock.Setup(r => r.GetAllLocations()).ReturnsAsync(breweries);

        IEnumerable<BreweryWithLocationDto> result = await _handler.Handle(
            new GetBreweryLocationsQuery(),
            CancellationToken.None
        );

        result
            .Select(b => b.BreweryPostId)
            .Should()
            .BeEquivalentTo(breweries.Select(b => b.BreweryPostId));
    }
}
