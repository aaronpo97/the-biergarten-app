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

    [Fact]
    public async Task Handle_SavesTheChangesForTheCaller()
    {
        Guid beerPostId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        UpdateBeerCommand command = CommandFor(beerPostId, userId);

        BeerPost? saved = null;
        _repoMock
            .Setup(r => r.UpdateAsync(It.IsAny<BeerPost>(), userId, It.IsAny<CancellationToken>()))
            .Callback<BeerPost, Guid, CancellationToken>((b, _, _) => saved = b)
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
    }

    public static TheoryData<Exception> RepositoryFailures =>
        [
            new NotFoundException("Beer not found."),
            new ForbiddenException("You are not authorized to modify this beer."),
            new ConflictException("Beer was modified by another request."),
        ];

    [Theory]
    [MemberData(nameof(RepositoryFailures))]
    public async Task Handle_PropagatesTheRepositoryFailure(Exception failure)
    {
        _repoMock
            .Setup(r =>
                r.UpdateAsync(It.IsAny<BeerPost>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(failure);

        Func<Task> act = () =>
            _handler.Handle(CommandFor(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeSameAs(failure);
    }
}
