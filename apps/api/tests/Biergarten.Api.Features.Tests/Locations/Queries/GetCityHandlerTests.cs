using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Queries.GetCity;
using Biergarten.Api.Features.Locations.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Locations.Queries;

public class GetCityHandlerTests
{
    private readonly GetCityHandler _handler;
    private readonly Mock<ILocationRepository> _repoMock = new();

    public GetCityHandlerTests()
    {
        _handler = new GetCityHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsId_WhenCityExists()
    {
        Guid cityId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetCityIdAsync("Toronto", "ON")).ReturnsAsync(cityId);

        Guid? result = await _handler.Handle(
            new GetCityQuery("Toronto", "ON"),
            CancellationToken.None
        );

        result.Should().Be(cityId);
    }

    [Fact]
    public async Task Handle_ReturnsNull_WhenCityDoesNotExist()
    {
        _repoMock
            .Setup(r => r.GetCityIdAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync((Guid?)null);

        Guid? result = await _handler.Handle(
            new GetCityQuery("Nowhere", "ON"),
            CancellationToken.None
        );

        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_PassesCityNameAndStateProvinceCodeToRepository()
    {
        _repoMock
            .Setup(r => r.GetCityIdAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync((Guid?)null);

        await _handler.Handle(new GetCityQuery("Toronto", "ON"), CancellationToken.None);

        _repoMock.Verify(r => r.GetCityIdAsync("Toronto", "ON"), Times.Once);
    }
}
