using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Commands.CreateCity;
using Biergarten.Api.Features.Locations.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Locations.Commands;

public class CreateCityHandlerTests
{
    private readonly CreateCityHandler _handler;
    private readonly Mock<ILocationRepository> _repoMock = new();

    public CreateCityHandlerTests()
    {
        _handler = new CreateCityHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsIdFromRepository()
    {
        int stateProvinceId = 100;
        int cityId = 200;
        _repoMock.Setup(r => r.CreateCityAsync("Toronto", stateProvinceId)).ReturnsAsync(cityId);

        int result = await _handler.Handle(
            new CreateCityCommand("Toronto", stateProvinceId),
            CancellationToken.None
        );

        result.Should().Be(cityId);
    }

    [Fact]
    public async Task Handle_PassesNameAndStateProvinceIdToRepository()
    {
        int stateProvinceId = 300;
        _repoMock
            .Setup(r => r.CreateCityAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(400);

        await _handler.Handle(
            new CreateCityCommand("Toronto", stateProvinceId),
            CancellationToken.None
        );

        _repoMock.Verify(r => r.CreateCityAsync("Toronto", stateProvinceId), Times.Once);
    }

    [Fact]
    public async Task Handle_PropagatesRepositoryException()
    {
        _repoMock
            .Setup(r => r.CreateCityAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ThrowsAsync(new InvalidOperationException("boom"));

        Func<Task> act = () =>
            _handler.Handle(new CreateCityCommand("Toronto", 500), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("boom");
    }
}
