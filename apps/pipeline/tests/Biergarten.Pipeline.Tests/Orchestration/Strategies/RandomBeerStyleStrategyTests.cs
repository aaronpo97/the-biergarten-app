using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Orchestration.Strategies;

namespace Biergarten.Pipeline.Tests.Orchestration.Strategies;

public class RandomBeerStyleStrategyTests
{
    private static readonly BeerStyle[] Styles =
    [
        new("Gose", "Sour.", null, 4.2m, 4.8m, 5, 15),
        new("Sahti", "Farmhouse.", null, 7.0m, 8.5m, 0, 15),
        new("Porter", "Dark.", null, 4.0m, 6.0m, 20, 40),
        new("Saison", "Spicy.", null, 5.0m, 7.0m, 20, 35),
    ];

    [Fact]
    public void SelectStyles_ReturnsTheRequestedNumberOfDistinctStyles()
    {
        IReadOnlyList<BeerStyle> selected = new RandomBeerStyleStrategy(new Random(1)).SelectStyles(
            Styles,
            3
        );

        selected.Should().HaveCount(3);
        selected.Select(style => style.StyleName).Should().OnlyHaveUniqueItems();
        selected.Should().OnlyContain(style => Styles.Contains(style));
    }

    [Fact]
    public void SelectStyles_WithTheSameSeed_ReturnsTheSameStyles()
    {
        IReadOnlyList<BeerStyle> first = new RandomBeerStyleStrategy(new Random(42)).SelectStyles(
            Styles,
            2
        );
        IReadOnlyList<BeerStyle> second = new RandomBeerStyleStrategy(new Random(42)).SelectStyles(
            Styles,
            2
        );

        first.Should().Equal(second);
    }

    [Fact]
    public void SelectStyles_WhenCountEqualsPoolSize_ReturnsEveryStyle()
    {
        IReadOnlyList<BeerStyle> selected = new RandomBeerStyleStrategy(new Random(7)).SelectStyles(
            Styles,
            Styles.Length
        );

        selected.Should().BeEquivalentTo(Styles);
    }

    [Fact]
    public void SelectStyles_WithTooFewStyles_ThrowsNamingBothCounts()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            new RandomBeerStyleStrategy(new Random(1)).SelectStyles(Styles, 5)
        );

        exception.Message.Should().Contain("5").And.Contain("4");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void SelectStyles_WithNonPositiveCount_Throws(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new RandomBeerStyleStrategy(new Random(1)).SelectStyles(Styles, count)
        );
    }
}
