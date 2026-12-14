using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Queries;
using Biergarten.Api.Features.Beers.Queries.GetBreweryBeers;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Queries;

public class GetBreweryBeersHandlerTests
{
    private readonly GetBreweryBeersHandler _handler;
    private readonly Mock<IBeerRepository> _repoMock = new();

    public GetBreweryBeersHandlerTests()
    {
        _handler = new GetBreweryBeersHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_PassesBreweryAndPaging_AndKeepsTheRepositoryOrder()
    {
        Guid breweryId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        BeerPost newer = BeerFixtures.LoadedBeer(name: "Newer");
        BeerPost older = BeerFixtures.LoadedBeer(name: "Older");
        _repoMock
            .Setup(r =>
                r.GetByBreweryAsync(breweryId, 10, 20, userId, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync([newer, older]);

        IEnumerable<BeerDto> result = await _handler.Handle(
            new GetBreweryBeersQuery(breweryId, 10, 20, userId),
            CancellationToken.None
        );

        result.Select(b => b.Name).Should().Equal("Newer", "Older");
    }

    [Fact]
    public async Task Handle_UsesDefaultLimitAndZeroOffset_WhenPagingIsAbsent()
    {
        Guid breweryId = Guid.NewGuid();
        _repoMock
            .Setup(r =>
                r.GetByBreweryAsync(
                    breweryId,
                    BeerListLimits.DefaultLimit,
                    0,
                    null,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync([]);

        IEnumerable<BeerDto> result = await _handler.Handle(
            new GetBreweryBeersQuery(breweryId, null, null),
            CancellationToken.None
        );

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_Throws_WhenTheBreweryDoesNotExist()
    {
        Guid breweryId = Guid.NewGuid();
        _repoMock
            .Setup(r =>
                r.GetByBreweryAsync(
                    breweryId,
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    null,
                    It.IsAny<CancellationToken>()
                )
            )
            .ThrowsAsync(new NotFoundException($"Brewery with ID {breweryId} not found."));

        Func<Task> act = () =>
            _handler.Handle(
                new GetBreweryBeersQuery(breweryId, null, null),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
