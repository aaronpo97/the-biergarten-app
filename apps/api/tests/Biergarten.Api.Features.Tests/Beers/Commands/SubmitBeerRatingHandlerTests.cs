using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Commands.SubmitBeerRating;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class SubmitBeerRatingHandlerTests
{
    private readonly SubmitBeerRatingHandler _handler;
    private readonly Mock<IBeerRatingRepository> _ratingRepoMock = new();

    public SubmitBeerRatingHandlerTests()
    {
        _handler = new SubmitBeerRatingHandler(_ratingRepoMock.Object);
    }

    [Fact]
    public async Task Handle_RecordsTheRating()
    {
        Guid beerPostId = Guid.NewGuid();
        Guid ratedById = Guid.NewGuid();

        await _handler.Handle(
            new SubmitBeerRatingCommand(beerPostId, ratedById, 4),
            CancellationToken.None
        );

        _ratingRepoMock.Verify(
            r => r.UpsertAsync(beerPostId, ratedById, 4, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    public static TheoryData<Exception> RepositoryFailures =>
        [
            new NotFoundException("Beer not found."),
            new NotFoundException("User not found."),
            new InvalidOperationException("Write failed."),
        ];

    [Theory]
    [MemberData(nameof(RepositoryFailures))]
    public async Task Handle_PropagatesTheRepositoryFailure(Exception failure)
    {
        _ratingRepoMock
            .Setup(r =>
                r.UpsertAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ThrowsAsync(failure);

        Func<Task> act = () =>
            _handler.Handle(
                new SubmitBeerRatingCommand(Guid.NewGuid(), Guid.NewGuid(), 4),
                CancellationToken.None
            );

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeSameAs(failure);
    }
}
