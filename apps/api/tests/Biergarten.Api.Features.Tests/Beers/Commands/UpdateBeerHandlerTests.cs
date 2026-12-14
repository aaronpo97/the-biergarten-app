using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Commands.UpdateBeer;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class UpdateBeerHandlerTests
{
    private readonly UpdateBeerHandler _handler;
    private readonly Mock<IBeerRepository> _repoMock = new();

    public UpdateBeerHandlerTests()
    {
        _handler = new UpdateBeerHandler(_repoMock.Object);
    }

    private static UpdateBeerCommand CommandFor(Guid beerPostId, Guid requestingUserId) =>
        new(
            beerPostId,
            requestingUserId,
            [1, 2, 3],
            "Renamed Lager",
            "A new description.",
            5.1m,
            25,
            Guid.NewGuid()
        );

    private void SetupOwnership(Guid beerPostId, BeerPostOwnership? ownership) =>
        _repoMock
            .Setup(r => r.GetOwnershipAsync(beerPostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ownership);

    [Fact]
    public async Task Handle_SavesTheChangesForTheCaller()
    {
        Guid beerPostId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        UpdateBeerCommand command = CommandFor(beerPostId, userId);
        SetupOwnership(beerPostId, new BeerPostOwnership(userId, [9, 9, 9]));

        BeerPost? saved = null;
        _repoMock
            .Setup(r =>
                r.UpdateAsync(
                    It.IsAny<BeerPost>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Callback<BeerPost, Guid?, CancellationToken>((b, _, _) => saved = b)
            .ReturnsAsync(() => BeerFixtures.LoadedBeer(beerPostId, "Renamed Lager"));

        BeerDto result = await _handler.Handle(command, CancellationToken.None);

        saved.Should().NotBeNull();
        saved!.BeerPostId.Should().Be(beerPostId);
        saved.RowVersion.Should().Equal(command.RowVersion);
        saved.Name.Should().Be(command.Name);
        saved.Description.Should().Be(command.Description);
        saved.Abv.Should().Be(command.Abv);
        saved.Ibu.Should().Be(command.Ibu);
        saved.BeerStyleId.Should().Be(command.BeerStyleId);
        result.Name.Should().Be("Renamed Lager");
        _repoMock.Verify(
            r => r.UpdateAsync(It.IsAny<BeerPost>(), userId, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ThrowsNotFound_WhenTheBeerDoesNotExist()
    {
        Guid beerPostId = Guid.NewGuid();
        SetupOwnership(beerPostId, null);

        Func<Task> act = () =>
            _handler.Handle(CommandFor(beerPostId, Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        _repoMock.Verify(
            r =>
                r.UpdateAsync(
                    It.IsAny<BeerPost>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }

    [Fact]
    public async Task Handle_ThrowsForbidden_WhenTheCallerDidNotCreateTheBeer()
    {
        Guid beerPostId = Guid.NewGuid();
        SetupOwnership(beerPostId, new BeerPostOwnership(Guid.NewGuid(), [1]));

        Func<Task> act = () =>
            _handler.Handle(CommandFor(beerPostId, Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        _repoMock.Verify(
            r =>
                r.UpdateAsync(
                    It.IsAny<BeerPost>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }

    public static TheoryData<Exception> RepositoryFailures =>
        [
            new NotFoundException("Beer style not found."),
            new ConflictException("Beer was modified by another request."),
        ];

    [Theory]
    [MemberData(nameof(RepositoryFailures))]
    public async Task Handle_PropagatesTheRepositoryFailure(Exception failure)
    {
        Guid beerPostId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        SetupOwnership(beerPostId, new BeerPostOwnership(userId, [1]));
        _repoMock
            .Setup(r =>
                r.UpdateAsync(
                    It.IsAny<BeerPost>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ThrowsAsync(failure);

        Func<Task> act = () =>
            _handler.Handle(CommandFor(beerPostId, userId), CancellationToken.None);

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeSameAs(failure);
    }
}
