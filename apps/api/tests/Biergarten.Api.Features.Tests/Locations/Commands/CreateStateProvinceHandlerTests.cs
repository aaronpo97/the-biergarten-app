using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Commands.CreateStateProvince;
using Biergarten.Api.Features.Locations.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Locations.Commands;

public class CreateStateProvinceHandlerTests
{
    private readonly CreateStateProvinceHandler _handler;
    private readonly Mock<ILocationRepository> _repoMock = new();

    public CreateStateProvinceHandlerTests()
    {
        _handler = new CreateStateProvinceHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsIdFromRepository()
    {
        int countryId = 100;
        int stateProvinceId = 200;
        _repoMock
            .Setup(r => r.CreateStateProvinceAsync("Ontario", "ON", countryId))
            .ReturnsAsync(stateProvinceId);

        int result = await _handler.Handle(
            new CreateStateProvinceCommand("Ontario", "ON", countryId),
            CancellationToken.None
        );

        result.Should().Be(stateProvinceId);
    }

    [Fact]
    public async Task Handle_PassesNameIsoCodeAndCountryIdToRepository()
    {
        int countryId = 300;
        _repoMock
            .Setup(r =>
                r.CreateStateProvinceAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())
            )
            .ReturnsAsync(400);

        await _handler.Handle(
            new CreateStateProvinceCommand("Ontario", "ON", countryId),
            CancellationToken.None
        );

        _repoMock.Verify(r => r.CreateStateProvinceAsync("Ontario", "ON", countryId), Times.Once);
    }

    [Fact]
    public async Task Handle_PropagatesRepositoryException()
    {
        _repoMock
            .Setup(r =>
                r.CreateStateProvinceAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())
            )
            .ThrowsAsync(new InvalidOperationException("boom"));

        Func<Task> act = () =>
            _handler.Handle(
                new CreateStateProvinceCommand("Ontario", "ON", 500),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("boom");
    }
}
