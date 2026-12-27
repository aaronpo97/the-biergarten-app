using AwesomeAssertions;
using Biergarten.Api.Features.Breweries.Commands.FeatureBrewery;
using Biergarten.Api.Features.Breweries.Repository;
using Biergarten.Api.Features.Breweries.Selection;
using Microsoft.Extensions.Time.Testing;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Commands;

public class FeatureBreweryHandlerTests
{
    private readonly Mock<IFeaturedBrewerySelectionStrategy> _strategy = new();
    private readonly FakeTimeProvider _time = new();

    [Fact]
    public async Task Handle_SelectsForTheCurrentInstant()
    {
        FeaturedBrewerySelectionResult featured = FeaturedBrewerySelectionResult.Featured(
            Guid.NewGuid()
        );
        _strategy
            .Setup(s => s.SelectAsync(_time.GetUtcNow().UtcDateTime, It.IsAny<CancellationToken>()))
            .ReturnsAsync(featured);

        FeaturedBrewerySelectionResult result = await new FeatureBreweryHandler(
            _strategy.Object,
            _time
        ).Handle(new(), TestContext.Current.CancellationToken);

        result.Should().Be(featured);
    }
}
