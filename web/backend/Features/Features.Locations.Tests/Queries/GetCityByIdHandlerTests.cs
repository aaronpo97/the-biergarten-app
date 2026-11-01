using AwesomeAssertions;
using Features.Locations.Dtos;
using Features.Locations.Queries.GetCityById;
using Features.Locations.Repository;
using Moq;

namespace Features.Locations.Tests.Queries;

public class GetCityByIdHandlerTests
{
    private readonly GetCityByIdHandler _handler;
    private readonly Mock<ILocationRepository> _repoMock = new();

    public GetCityByIdHandlerTests()
    {
        _handler = new GetCityByIdHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsCity_WhenFound()
    {
        CityDto city = new(Guid.NewGuid(), "Toronto", "Ontario", "ON", "Canada", "CA", 3);
        _repoMock.Setup(r => r.GetCityByIdAsync(city.CityId)).ReturnsAsync(city);

        CityDto? result = await _handler.Handle(
            new GetCityByIdQuery(city.CityId),
            CancellationToken.None
        );

        result.Should().Be(city);
    }

    [Fact]
    public async Task Handle_ReturnsNull_WhenNotFound()
    {
        Guid id = Guid.NewGuid();
        _repoMock.Setup(r => r.GetCityByIdAsync(id)).ReturnsAsync((CityDto?)null);

        CityDto? result = await _handler.Handle(new GetCityByIdQuery(id), CancellationToken.None);

        result.Should().BeNull();
    }
}
