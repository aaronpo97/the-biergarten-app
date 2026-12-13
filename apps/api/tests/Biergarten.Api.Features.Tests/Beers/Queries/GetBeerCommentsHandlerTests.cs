using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Queries;
using Biergarten.Api.Features.Beers.Queries.GetBeerComments;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Queries;

public class GetBeerCommentsHandlerTests
{
    private readonly GetBeerCommentsHandler _handler;
    private readonly Mock<IBeerCommentRepository> _repoMock = new();

    public GetBeerCommentsHandlerTests()
    {
        _handler = new GetBeerCommentsHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_PassesBeerAndPaging_AndKeepsTheRepositoryOrder()
    {
        Guid beerPostId = Guid.NewGuid();
        _repoMock
            .Setup(r => r.GetByBeerAsync(beerPostId, 10, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new BeerComment { Comment = "Newer" },
                new BeerComment { Comment = "Older" },
            ]);

        IEnumerable<BeerCommentDto> result = await _handler.Handle(
            new GetBeerCommentsQuery(beerPostId, 10, 20),
            CancellationToken.None
        );

        result.Select(c => c.Comment).Should().Equal("Newer", "Older");
    }

    [Fact]
    public async Task Handle_UsesDefaultLimitAndZeroOffset_WhenPagingIsAbsent()
    {
        Guid beerPostId = Guid.NewGuid();
        _repoMock
            .Setup(r =>
                r.GetByBeerAsync(
                    beerPostId,
                    BeerListLimits.DefaultLimit,
                    0,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync([]);

        IEnumerable<BeerCommentDto> result = await _handler.Handle(
            new GetBeerCommentsQuery(beerPostId, null, null),
            CancellationToken.None
        );

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_Throws_WhenTheBeerDoesNotExist()
    {
        _repoMock
            .Setup(r =>
                r.GetByBeerAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ThrowsAsync(new NotFoundException("Beer not found."));

        Func<Task> act = () =>
            _handler.Handle(
                new GetBeerCommentsQuery(Guid.NewGuid(), null, null),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
