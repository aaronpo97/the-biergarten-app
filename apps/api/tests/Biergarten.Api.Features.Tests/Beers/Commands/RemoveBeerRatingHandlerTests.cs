using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Commands.RemoveBeerRating;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class RemoveBeerRatingHandlerTests
{
    private readonly RemoveBeerRatingHandler _handler;
    private readonly Mock<IBeerRatingRepository> _ratingRepoMock = new();

    public RemoveBeerRatingHandlerTests()
    {
        _handler = new RemoveBeerRatingHandler(_ratingRepoMock.Object);
    }

    [Fact]
    public async Task Handle_RemovesTheRating()
    {
        Guid beerPostId = Guid.NewGuid();
        Guid ratedById = Guid.NewGuid();

        await _handler.Handle(
            new RemoveBeerRatingCommand(beerPostId, ratedById),
            CancellationToken.None
        );

        _ratingRepoMock.Verify(
            r => r.RemoveAsync(beerPostId, ratedById, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    public static TheoryData<Exception> RepositoryFailures =>
        [new NotFoundException("Beer not found."), new InvalidOperationException("Write failed.")];

    [Theory]
    [MemberData(nameof(RepositoryFailures))]
    public async Task Handle_PropagatesTheRepositoryFailure(Exception failure)
    {
        _ratingRepoMock
            .Setup(r =>
                r.RemoveAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(failure);

        Func<Task> act = () =>
            _handler.Handle(
                new RemoveBeerRatingCommand(Guid.NewGuid(), Guid.NewGuid()),
                CancellationToken.None
            );

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeSameAs(failure);
    }
}
