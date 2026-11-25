using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Dtos;
using Biergarten.Api.Features.Locations.Queries.GetCityById;
using Biergarten.Api.Features.Locations.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Locations.Queries;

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
