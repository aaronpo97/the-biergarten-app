using AwesomeAssertions;
using Biergarten.Pipeline.Orchestration.Strategies;

namespace Biergarten.Pipeline.Tests.Orchestration.Strategies;

public class BreweryStrategyTests
{
    [Fact]
    public void RandomFoundedYearStrategy_GivesYearsInTheDefaultRange()
    {
        RandomFoundedYearStrategy strategy = new(new Random(1));

        Enumerable
            .Range(0, 500)
            .Select(_ => strategy.Next())
            .Should()
            .OnlyContain(year =>
                year >= RandomFoundedYearStrategy.DefaultEarliestYear
                && year <= RandomFoundedYearStrategy.DefaultLatestYear
            );
    }

    [Fact]
    public void RandomFoundedYearStrategy_WithOneYearRange_GivesThatYear()
    {
        RandomFoundedYearStrategy strategy = new(new Random(1), 1990, 1990);

        strategy.Next().Should().Be(1990);
    }

    [Fact]
    public void RandomFoundedYearStrategy_WhenTheLatestYearIsBeforeTheEarliest_Throws()
    {
        Action create = () => new RandomFoundedYearStrategy(new Random(1), 2000, 1999);

        create.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void RandomFoundedYearStrategy_WithTheSameSeed_GivesTheSameYears()
    {
        RandomFoundedYearStrategy first = new(new Random(42));
        RandomFoundedYearStrategy second = new(new Random(42));

        Enumerable
            .Range(0, 30)
            .Select(_ => first.Next())
            .Should()
            .Equal(Enumerable.Range(0, 30).Select(_ => second.Next()));
    }

    [Fact]
    public void ShuffledBreweryTypeStrategy_UsesEveryTypeOnceBeforeAnyRepeats()
    {
        ShuffledBreweryTypeStrategy strategy = new(new Random(1));
        int count = ShuffledBreweryTypeStrategy.BreweryTypes.Count;

        foreach (
            string[] round in Enumerable
                .Range(0, count * 3)
                .Select(_ => strategy.Next())
                .Chunk(count)
        )
            round.Should().BeEquivalentTo(ShuffledBreweryTypeStrategy.BreweryTypes);
    }
}
