using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Infrastructure.Generation;

namespace Biergarten.Pipeline.Tests.Infrastructure.Generation;

public class MockDataGeneratorTests
{
    private static readonly ExportedBrewery Harbourwall = new(
        1,
        new City(
            "Montréal",
            "Quebec",
            "CA-QC",
            "Canada",
            "CA",
            -73.5673,
            45.5017,
            ["fr", "en"],
            PostalCodeSpec.Empty,
            [TestSources.Article()],
            [TestSources.GeoNames]
        ),
        new GeneratedBrewery("Harbourwall Brewing", "The fog comes in.", "Brasserie", "La brume.")
    );

    private static readonly BeerStyle Gose = new(
        "Gose",
        "A sour, salty wheat beer.",
        null,
        4.2m,
        4.8m,
        5,
        15
    );

    [Fact]
    public async Task PrepareBeer_ReturnsTheSameBeerForTheSameInputs()
    {
        MockDataGenerator generator = new();

        GeneratedBeer first = await generator
            .PrepareBeer(Harbourwall, Gose, [])
            .RunAsync(TestContext.Current.CancellationToken);
        GeneratedBeer second = await generator
            .PrepareBeer(Harbourwall, Gose, [])
            .RunAsync(TestContext.Current.CancellationToken);

        first.Should().Be(second);
    }

    [Fact]
    public async Task PrepareBeer_ForTwoBreweriesWithTheSameName_ReturnsDifferentBeers()
    {
        MockDataGenerator generator = new();

        GeneratedBeer first = await generator
            .PrepareBeer(Harbourwall, Gose, [])
            .RunAsync(TestContext.Current.CancellationToken);
        GeneratedBeer second = await generator
            .PrepareBeer(Harbourwall with { BreweryId = 2 }, Gose, [])
            .RunAsync(TestContext.Current.CancellationToken);

        first.Should().NotBe(second);
    }

    [Fact]
    public async Task PrepareBeer_ProducesABeerThatPassesValidation()
    {
        GeneratedBeer beer = await new MockDataGenerator()
            .PrepareBeer(Harbourwall, Gose, [])
            .RunAsync(TestContext.Current.CancellationToken);

        string json = System.Text.Json.JsonSerializer.Serialize(beer);
        GenerationValidation.ValidateBeer(json, Gose, [], out _).Should().BeNull();
        beer.Name.Should().Contain("Gose");
    }

    [Fact]
    public async Task PrepareBeer_WithAStyleMissingARange_ThrowsNamingTheStyle()
    {
        BeerStyle noRange = Gose with { MinAbv = null };

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
                new MockDataGenerator()
                    .PrepareBeer(Harbourwall, noRange, [])
                    .RunAsync(TestContext.Current.CancellationToken)
        );

        exception.Message.Should().Contain("Gose").And.Contain("ABV and IBU ranges");
    }

    [Fact]
    public void Prompts_AreNull()
    {
        MockDataGenerator generator = new();

        generator.UserSystemPrompt.Should().BeNull();
        generator.BrewerySystemPrompt.Should().BeNull();
        generator.BeerSystemPrompt.Should().BeNull();
        generator.PrepareBeer(Harbourwall, Gose, []).UserPrompt.Should().BeNull();
    }
}
