using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Queries.GetBeerById;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Queries;

public class GetBeerByIdHandlerTests
{
    private readonly GetBeerByIdHandler _handler;
    private readonly Mock<IBeerRepository> _repoMock = new();

    public GetBeerByIdHandlerTests()
    {
        _handler = new GetBeerByIdHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsDto_WhenBeerExists()
    {
        BeerPost beer = BeerFixtures.LoadedBeer();
        _repoMock
            .Setup(r => r.GetByIdAsync(beer.BeerPostId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(beer);

        BeerDto? result = await _handler.Handle(
            new GetBeerByIdQuery(beer.BeerPostId),
            CancellationToken.None
        );

        result.Should().NotBeNull();
        result!.BeerPostId.Should().Be(beer.BeerPostId);
        result.Name.Should().Be(beer.Name);
    }

    [Fact]
    public async Task Handle_PassesTheRequestingUser_AndMapsTheAggregates()
    {
        Guid userId = Guid.NewGuid();
        BeerPost beer = BeerFixtures.LoadedBeer();
        beer.AverageRating = 3.5;
        beer.RatingCount = 2;
        beer.YourRating = 4;
        beer.LikeCount = 3;
        beer.YouLiked = true;
        _repoMock
            .Setup(r => r.GetByIdAsync(beer.BeerPostId, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(beer);

        BeerDto? result = await _handler.Handle(
            new GetBeerByIdQuery(beer.BeerPostId, userId),
            CancellationToken.None
        );

        result!.AverageRating.Should().Be(3.5);
        result.RatingCount.Should().Be(2);
        result.YourRating.Should().Be(4);
        result.LikeCount.Should().Be(3);
        result.YouLiked.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ReturnsNull_WhenBeerDoesNotExist()
    {
        _repoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BeerPost?)null);

        BeerDto? result = await _handler.Handle(
            new GetBeerByIdQuery(Guid.NewGuid()),
            CancellationToken.None
        );

        result.Should().BeNull();
    }
}
