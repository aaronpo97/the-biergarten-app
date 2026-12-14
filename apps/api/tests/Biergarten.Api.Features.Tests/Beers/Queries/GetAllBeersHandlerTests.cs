using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Queries;
using Biergarten.Api.Features.Beers.Queries.GetAllBeers;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Queries;

public class GetAllBeersHandlerTests
{
    private readonly GetAllBeersHandler _handler;
    private readonly Mock<IBeerRepository> _repoMock = new();

    public GetAllBeersHandlerTests()
    {
        _handler = new GetAllBeersHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_PassesPaging_AndKeepsTheRepositoryOrder()
    {
        Guid userId = Guid.NewGuid();
        BeerPost newer = BeerFixtures.LoadedBeer(name: "Newer");
        BeerPost older = BeerFixtures.LoadedBeer(name: "Older");
        _repoMock
            .Setup(r => r.GetAllAsync(10, 20, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([newer, older]);

        IEnumerable<BeerDto> result = await _handler.Handle(
            new GetAllBeersQuery(10, 20, userId),
            CancellationToken.None
        );

        result.Select(b => b.Name).Should().Equal("Newer", "Older");
    }

    [Fact]
    public async Task Handle_UsesDefaultLimitAndZeroOffset_WhenPagingIsAbsent()
    {
        _repoMock
            .Setup(r =>
                r.GetAllAsync(BeerListLimits.DefaultLimit, 0, null, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync([BeerFixtures.LoadedBeer(name: "Only")]);

        IEnumerable<BeerDto> result = await _handler.Handle(
            new GetAllBeersQuery(null, null),
            CancellationToken.None
        );

        result.Select(b => b.Name).Should().Equal("Only");
    }

    [Fact]
    public async Task Handle_ReturnsEmpty_WhenNoBeersExist()
    {
        _repoMock
            .Setup(r =>
                r.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), null, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync([]);

        IEnumerable<BeerDto> result = await _handler.Handle(
            new GetAllBeersQuery(null, null),
            CancellationToken.None
        );

        result.Should().BeEmpty();
    }
}
