using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Commands.CreateBrewery;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Commands;

public class CreateBreweryHandlerTests
{
    private readonly CreateBreweryHandler _handler;
    private readonly Mock<IBreweryRepository> _repoMock = new();

    public CreateBreweryHandlerTests()
    {
        _handler = new CreateBreweryHandler(_repoMock.Object);
    }

    private static CreateBreweryLocation ValidLocation() =>
        new(Guid.NewGuid(), "123 Main St", null, "12345", new(43.6532, -79.3832));

    [Fact]
    public async Task Handle_PersistsEntity_WithNewIdsAndCreatedAt()
    {
        CreateBreweryCommand command = new(Guid.NewGuid(), "MyBrew", "Desc", ValidLocation());

        BreweryPost? persisted = null;
        _repoMock
            .Setup(r => r.CreateAsync(It.IsAny<BreweryPost>()))
            .Callback<BreweryPost, CancellationToken>((b, _) => persisted = b)
            .Returns(Task.CompletedTask);
        _repoMock
            .Setup(r =>
                r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(() => persisted);

        DateTime before = DateTime.UtcNow;
        BreweryDto result = await _handler.Handle(command, CancellationToken.None);
        DateTime after = DateTime.UtcNow;

        persisted.Should().NotBeNull();
        persisted!.BreweryPostId.Should().NotBe(Guid.Empty);
        persisted.PostedById.Should().Be(command.PostedById);
        persisted.BreweryName.Should().Be("MyBrew");
        persisted.Description.Should().Be("Desc");
        persisted.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        persisted.UpdatedAt.Should().BeNull();

        persisted.Location.Should().NotBeNull();
        persisted.Location!.BreweryPostLocationId.Should().NotBe(Guid.Empty);
        persisted.Location.BreweryPostLocationId.Should().NotBe(persisted.BreweryPostId);
        persisted.Location.CityId.Should().Be(command.Location.CityId);
        persisted.Location.AddressLine1.Should().Be(command.Location.AddressLine1);
        persisted.Location.PostalCode.Should().Be(command.Location.PostalCode);

        _repoMock.Verify(r => r.CreateAsync(It.IsAny<BreweryPost>()), Times.Once);
        _repoMock.Verify(
            r =>
                r.GetByIdAsync(
                    persisted.BreweryPostId,
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );

        result.BreweryName.Should().Be("MyBrew");
        persisted.Location.Coordinates.Should().Be(new CoordinateData(43.6532, -79.3832));
        result.Location!.Coordinates.Should().Be(new CoordinatesDto(43.6532, -79.3832));
    }

    [Fact]
    public async Task Handle_ThrowsInvariantViolation_WhenBreweryNotFoundAfterCreation()
    {
        CreateBreweryCommand command = new(Guid.NewGuid(), "MyBrew", "Desc", ValidLocation());

        _repoMock.Setup(r => r.CreateAsync(It.IsAny<BreweryPost>())).Returns(Task.CompletedTask);
        _repoMock
            .Setup(r =>
                r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync((BreweryPost?)null);

        Func<Task> act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvariantViolationException>();
    }
}
