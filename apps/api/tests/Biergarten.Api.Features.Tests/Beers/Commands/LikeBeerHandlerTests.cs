using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Commands.LikeBeer;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class LikeBeerHandlerTests
{
    private readonly LikeBeerHandler _handler;
    private readonly Mock<IBeerLikeRepository> _likeRepoMock = new();

    public LikeBeerHandlerTests()
    {
        _handler = new LikeBeerHandler(_likeRepoMock.Object);
    }

    [Fact]
    public async Task Handle_RecordsTheLike()
    {
        Guid beerPostId = Guid.NewGuid();
        Guid likedById = Guid.NewGuid();

        await _handler.Handle(new LikeBeerCommand(beerPostId, likedById), CancellationToken.None);

        _likeRepoMock.Verify(
            r => r.LikeAsync(beerPostId, likedById, It.IsAny<CancellationToken>()),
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
                r.LikeAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(failure);

        Func<Task> act = () =>
            _handler.Handle(
                new LikeBeerCommand(Guid.NewGuid(), Guid.NewGuid()),
                CancellationToken.None
            );

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeSameAs(failure);
    }
}
