using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Commands.DeleteBeer;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class DeleteBeerHandlerTests
{
    private readonly DeleteBeerHandler _handler;
    private readonly Mock<IBeerRepository> _repoMock = new();

    public DeleteBeerHandlerTests()
    {
        _handler = new DeleteBeerHandler(_repoMock.Object);
    }

    private void SetupOwnership(Guid beerPostId, BeerPostOwnership? ownership) =>
        _repoMock
            .Setup(r => r.GetOwnershipAsync(beerPostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ownership);

    [Fact]
    public async Task Handle_DeletesTheRowVersionThatTheCheckRead()
    {
        Guid beerPostId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        byte[] rowVersion = [1, 2, 3];
        SetupOwnership(beerPostId, new BeerPostOwnership(userId, rowVersion));

        await _handler.Handle(new DeleteBeerCommand(beerPostId, userId), CancellationToken.None);

        _repoMock.Verify(
            r => r.DeleteAsync(beerPostId, rowVersion, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ThrowsNotFound_WhenTheBeerDoesNotExist()
    {
        Guid beerPostId = Guid.NewGuid();
        SetupOwnership(beerPostId, null);

        Func<Task> act = () =>
            _handler.Handle(
                new DeleteBeerCommand(beerPostId, Guid.NewGuid()),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<NotFoundException>();
        _repoMock.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Handle_ThrowsForbidden_WhenTheCallerDidNotCreateTheBeer()
    {
        Guid beerPostId = Guid.NewGuid();
        SetupOwnership(beerPostId, new BeerPostOwnership(Guid.NewGuid(), [1]));

        Func<Task> act = () =>
            _handler.Handle(
                new DeleteBeerCommand(beerPostId, Guid.NewGuid()),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<ForbiddenException>();
        _repoMock.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    public static TheoryData<Exception> RepositoryFailures =>
        [
            new NotFoundException("Beer not found."),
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
                r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(failure);

        Func<Task> act = () =>
            _handler.Handle(new DeleteBeerCommand(beerPostId, userId), CancellationToken.None);

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeSameAs(failure);
    }
}
