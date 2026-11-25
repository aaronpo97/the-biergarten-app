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
        Guid stateProvinceId = Guid.NewGuid();
        Guid cityId = Guid.NewGuid();
        _repoMock.Setup(r => r.CreateCityAsync("Toronto", stateProvinceId)).ReturnsAsync(cityId);

        Guid result = await _handler.Handle(
            new CreateCityCommand("Toronto", stateProvinceId),
            CancellationToken.None
        );

        result.Should().Be(cityId);
    }

    [Fact]
    public async Task Handle_PassesNameAndStateProvinceIdToRepository()
    {
        Guid stateProvinceId = Guid.NewGuid();
        _repoMock
            .Setup(r => r.CreateCityAsync(It.IsAny<string>(), It.IsAny<Guid>()))
            .ReturnsAsync(Guid.NewGuid());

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
            .Setup(r => r.CreateCityAsync(It.IsAny<string>(), It.IsAny<Guid>()))
            .ThrowsAsync(new InvalidOperationException("boom"));

        Func<Task> act = () =>
            _handler.Handle(
                new CreateCityCommand("Toronto", Guid.NewGuid()),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("boom");
    }
}
