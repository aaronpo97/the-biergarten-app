using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Commands.SubmitBreweryRating;
using Biergarten.Api.Features.Breweries.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Commands;

public class SubmitBreweryRatingHandlerTests
{
    private readonly SubmitBreweryRatingHandler _handler;
    private readonly Mock<IBreweryRatingRepository> _ratingRepoMock = new();

    public SubmitBreweryRatingHandlerTests()
    {
        _handler = new SubmitBreweryRatingHandler(_ratingRepoMock.Object);
    }

    [Fact]
    public async Task Handle_RecordsTheRating()
    {
        Guid breweryPostId = Guid.NewGuid();
        Guid ratedById = Guid.NewGuid();

        await _handler.Handle(
            new SubmitBreweryRatingCommand(breweryPostId, ratedById, 4),
            CancellationToken.None
        );

        _ratingRepoMock.Verify(
            r => r.UpsertAsync(breweryPostId, ratedById, 4, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithUnknownBrewery_PropagatesNotFoundException()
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
            .ThrowsAsync(new NotFoundException("Brewery not found."));

        Func<Task> act = () =>
            _handler.Handle(
                new SubmitBreweryRatingCommand(Guid.NewGuid(), Guid.NewGuid(), 4),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
