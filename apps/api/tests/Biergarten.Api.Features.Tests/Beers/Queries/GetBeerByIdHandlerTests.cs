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
            .Setup(r => r.GetByIdAsync(beer.BeerPostId, It.IsAny<CancellationToken>()))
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
    public async Task Handle_ReturnsNull_WhenBeerDoesNotExist()
    {
        _repoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BeerPost?)null);

        BeerDto? result = await _handler.Handle(
            new GetBeerByIdQuery(Guid.NewGuid()),
            CancellationToken.None
        );

        result.Should().BeNull();
    }
}
