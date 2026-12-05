using AwesomeAssertions;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Queries.GetAllBeerStyles;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Queries;

public class GetAllBeerStylesHandlerTests
{
    private readonly GetAllBeerStylesHandler _handler;
    private readonly Mock<IBeerStyleRepository> _repoMock = new();

    public GetAllBeerStylesHandlerTests()
    {
        _handler = new GetAllBeerStylesHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_PassesPaging_AndReturnsTheRepositoryResult()
    {
        BeerStyleDto[] styles =
        [
            new(Guid.NewGuid(), "Dunkel", null),
            new(Guid.NewGuid(), "Helles", "A pale lager."),
        ];
        _repoMock
            .Setup(r => r.GetAllAsync(10, 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(styles);

        IEnumerable<BeerStyleDto> result = await _handler.Handle(
            new GetAllBeerStylesQuery(10, 5),
            CancellationToken.None
        );

        result.Should().Equal(styles);
    }
}
