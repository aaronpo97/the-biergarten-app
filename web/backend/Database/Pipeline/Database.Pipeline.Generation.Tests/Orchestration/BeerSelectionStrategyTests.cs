using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Orchestration;

namespace Biergarten.Pipeline.Tests.Orchestration;

public class BeerSelectionStrategyTests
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
        IReadOnlyList<BeerStyle> selected = BeerSelectionStrategy.SelectStyles(
            Styles,
            3,
            new Random(1)
        );

        selected.Should().HaveCount(3);
        selected.Select(style => style.StyleName).Should().OnlyHaveUniqueItems();
        selected.Should().OnlyContain(style => Styles.Contains(style));
    }

    [Fact]
    public void SelectStyles_WithTheSameSeed_ReturnsTheSameStyles()
    {
        IReadOnlyList<BeerStyle> first = BeerSelectionStrategy.SelectStyles(
            Styles,
            2,
            new Random(42)
        );
        IReadOnlyList<BeerStyle> second = BeerSelectionStrategy.SelectStyles(
            Styles,
            2,
            new Random(42)
        );

        first.Should().Equal(second);
    }

    [Fact]
    public void SelectStyles_WhenCountEqualsPoolSize_ReturnsEveryStyle()
    {
        IReadOnlyList<BeerStyle> selected = BeerSelectionStrategy.SelectStyles(
            Styles,
            Styles.Length,
            new Random(7)
        );

        selected.Should().BeEquivalentTo(Styles);
    }

    [Fact]
    public void SelectStyles_WithTooFewStyles_ThrowsNamingBothCounts()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            BeerSelectionStrategy.SelectStyles(Styles, 5, new Random(1))
        );

        exception.Message.Should().Contain("5").And.Contain("4");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void SelectStyles_WithNonPositiveCount_Throws(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BeerSelectionStrategy.SelectStyles(Styles, count, new Random(1))
        );
    }
}
