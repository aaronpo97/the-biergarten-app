using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Commands.CreateBeer;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class CreateBeerHandlerTests
{
    private readonly CreateBeerHandler _handler;
    private readonly Mock<IBeerRepository> _repoMock = new();

    public CreateBeerHandlerTests()
    {
        _handler = new CreateBeerHandler(_repoMock.Object);
    }

    private static CreateBeerCommand ValidCommand() =>
        new(
            Guid.NewGuid(),
            "Test Lager",
            "A crisp lager.",
            4.8m,
            22,
            Guid.NewGuid(),
            Guid.NewGuid()
        );

    [Fact]
    public async Task Handle_PersistsEntity_AndReturnsTheStoredBeer()
    {
        CreateBeerCommand command = ValidCommand();
        BeerPost? persisted = null;
        _repoMock
            .Setup(r => r.CreateAsync(It.IsAny<BeerPost>(), It.IsAny<CancellationToken>()))
            .Callback<BeerPost, CancellationToken>((b, _) => persisted = b)
            .Returns(Task.CompletedTask);
        _repoMock
            .Setup(r =>
                r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync((Guid id, Guid? _, CancellationToken _) => BeerFixtures.LoadedBeer(id));

        BeerDto result = await _handler.Handle(command, CancellationToken.None);

        persisted.Should().NotBeNull();
        persisted!.BeerPostId.Should().NotBe(Guid.Empty);
        persisted.PostedById.Should().Be(command.PostedById);
        persisted.Name.Should().Be(command.Name);
        persisted.Description.Should().Be(command.Description);
        persisted.Abv.Should().Be(command.Abv);
        persisted.Ibu.Should().Be(command.Ibu);
        persisted.BrewedById.Should().Be(command.BreweryPostId);
        persisted.BeerStyleId.Should().Be(command.BeerStyleId);
        persisted.UpdatedAt.Should().BeNull();

        result.BeerPostId.Should().Be(persisted.BeerPostId);
        _repoMock.Verify(
            r =>
                r.GetByIdAsync(
                    persisted.BeerPostId,
                    persisted.PostedById,
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_PropagatesNotFoundException_WhenBreweryOrStyleIsMissing()
    {
        _repoMock
            .Setup(r => r.CreateAsync(It.IsAny<BeerPost>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new NotFoundException("Brewery not found."));

        Func<Task> act = () => _handler.Handle(ValidCommand(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        _repoMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Handle_ThrowsInvalidOperationException_WhenBeerNotFoundAfterCreation()
    {
        _repoMock
            .Setup(r => r.CreateAsync(It.IsAny<BeerPost>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _repoMock
            .Setup(r =>
                r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync((BeerPost?)null);

        Func<Task> act = () => _handler.Handle(ValidCommand(), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
