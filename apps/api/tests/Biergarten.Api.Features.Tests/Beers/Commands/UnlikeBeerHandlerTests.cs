using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Commands.UnlikeBeer;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class UnlikeBeerHandlerTests
{
    private readonly UnlikeBeerHandler _handler;
    private readonly Mock<IBeerLikeRepository> _likeRepoMock = new();

    public UnlikeBeerHandlerTests()
    {
        _handler = new UnlikeBeerHandler(_likeRepoMock.Object);
    }

    [Fact]
    public async Task Handle_RemovesTheLike()
    {
        Guid beerPostId = Guid.NewGuid();
        Guid likedById = Guid.NewGuid();

        await _handler.Handle(new UnlikeBeerCommand(beerPostId, likedById), CancellationToken.None);

        _likeRepoMock.Verify(
            r => r.UnlikeAsync(beerPostId, likedById, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    public static TheoryData<Exception> RepositoryFailures =>
        [new NotFoundException("Beer not found."), new InvalidOperationException("Write failed.")];

    [Theory]
    [MemberData(nameof(RepositoryFailures))]
    public async Task Handle_PropagatesTheRepositoryFailure(Exception failure)
    {
        _likeRepoMock
            .Setup(r =>
                r.UnlikeAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(failure);

        Func<Task> act = () =>
            _handler.Handle(
                new UnlikeBeerCommand(Guid.NewGuid(), Guid.NewGuid()),
                CancellationToken.None
            );

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeSameAs(failure);
    }
}
