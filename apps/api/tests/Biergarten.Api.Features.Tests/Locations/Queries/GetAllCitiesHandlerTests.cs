using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Dtos;
using Biergarten.Api.Features.Locations.Queries.GetAllCities;
using Biergarten.Api.Features.Locations.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Locations.Queries;

public class GetAllCitiesHandlerTests
{
    private readonly GetAllCitiesHandler _handler;
    private readonly Mock<ILocationRepository> _repoMock = new();

    public GetAllCitiesHandlerTests()
    {
        _handler = new GetAllCitiesHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsCitiesFromRepository()
    {
        List<CityDto> cities =
        [
            new(Guid.NewGuid(), "Toronto", "Ontario", "ON", "Canada", "CA", 3),
            new(Guid.NewGuid(), "Montreal", "Quebec", "QC", "Canada", "CA", 0),
        ];
        _repoMock.Setup(r => r.GetAllCitiesAsync(null, null)).ReturnsAsync(cities);

        IEnumerable<CityDto> result = await _handler.Handle(
            new GetAllCitiesQuery(null, null),
            CancellationToken.None
        );

        result.Should().Equal(cities);
    }

    [Fact]
    public async Task Handle_PassesLimitAndOffsetToRepository()
    {
        _repoMock
            .Setup(r => r.GetAllCitiesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
            .ReturnsAsync([]);

        await _handler.Handle(new GetAllCitiesQuery(10, 20), CancellationToken.None);

        _repoMock.Verify(r => r.GetAllCitiesAsync(10, 20), Times.Once);
    }

    [Fact]
    public async Task Handle_ReturnsEmpty_WhenRepositoryHasNoCities()
    {
        _repoMock
            .Setup(r => r.GetAllCitiesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
            .ReturnsAsync([]);

        IEnumerable<CityDto> result = await _handler.Handle(
            new GetAllCitiesQuery(null, null),
            CancellationToken.None
        );

        result.Should().BeEmpty();
    }
}
