using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Commands.CreateCountry;
using Biergarten.Api.Features.Locations.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Locations.Commands;

public class CreateCountryHandlerTests
{
    private readonly CreateCountryHandler _handler;
    private readonly Mock<ILocationRepository> _repoMock = new();

    public CreateCountryHandlerTests()
    {
        _handler = new CreateCountryHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsIdFromRepository()
    {
        Guid countryId = Guid.NewGuid();
        _repoMock.Setup(r => r.CreateCountryAsync("Canada", "CA")).ReturnsAsync(countryId);

        Guid result = await _handler.Handle(
            new CreateCountryCommand("Canada", "CA"),
            CancellationToken.None
        );

        result.Should().Be(countryId);
    }

    [Fact]
    public async Task Handle_PassesNameAndIsoCodeToRepository()
    {
        _repoMock
            .Setup(r => r.CreateCountryAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(Guid.NewGuid());

        await _handler.Handle(new CreateCountryCommand("Canada", "CA"), CancellationToken.None);

        _repoMock.Verify(r => r.CreateCountryAsync("Canada", "CA"), Times.Once);
    }

    [Fact]
    public async Task Handle_PropagatesRepositoryException()
    {
        _repoMock
            .Setup(r => r.CreateCountryAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("boom"));

        Func<Task> act = () =>
            _handler.Handle(new CreateCountryCommand("Canada", "CA"), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("boom");
    }
}
