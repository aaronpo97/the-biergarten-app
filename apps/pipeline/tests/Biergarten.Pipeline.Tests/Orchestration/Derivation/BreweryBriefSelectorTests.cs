using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Orchestration.Derivation;
using Biergarten.Pipeline.Orchestration.Strategies;
using Moq;

namespace Biergarten.Pipeline.Tests.Orchestration.Derivation;

public class BreweryBriefSelectorTests
{
    [Fact]
    public void Next_TakesTheYearAndTypeFromTheStrategies()
    {
        Mock<IFoundedYearStrategy> years = new();
        years.Setup(y => y.Next()).Returns(1999);
        Mock<IBreweryTypeStrategy> types = new();
        types.Setup(t => t.Next()).Returns("Brewpub");

        BreweryBrief brief = new BreweryBriefSelector(
            new Random(1),
            years.Object,
            types.Object
        ).Next();

        brief.FoundedYear.Should().Be(1999);
        brief.BreweryType.Should().Be("Brewpub");
    }

    private static List<BreweryBrief> Take(int seed, int count)
    {
        Random random = new(seed);
        BreweryBriefSelector selector = new(
            random,
            new RandomFoundedYearStrategy(random),
            new ShuffledBreweryTypeStrategy(random)
        );
        return [.. Enumerable.Range(0, count).Select(_ => selector.Next())];
    }

    [Fact]
    public void Next_UsesEveryEntryOnceBeforeAnyEntryRepeats()
    {
        int count = BreweryBriefSelector.Openings.Count;
        BreweryBriefSelector.BuildingDetails.Should().HaveCount(count);
        BreweryBriefSelector.EndingPlaces.Should().HaveCount(count);
        BreweryBriefSelector.BrewingMethods.Should().HaveCount(count);

        List<BreweryBrief> briefs = Take(seed: 1, count * 2);

        foreach (BreweryBrief[] round in briefs.Chunk(count))
        {
            round
                .Select(brief => brief.Opening)
                .Should()
                .BeEquivalentTo(BreweryBriefSelector.Openings);
            round
                .Select(brief => brief.BuildingDetail)
                .Should()
                .BeEquivalentTo(BreweryBriefSelector.BuildingDetails);
            round
                .Select(brief => brief.EndingPlace)
                .Should()
                .BeEquivalentTo(BreweryBriefSelector.EndingPlaces);
            round
                .Select(brief => brief.BrewingMethod)
                .Should()
                .BeEquivalentTo(BreweryBriefSelector.BrewingMethods);
        }
    }

    [Fact]
    public void Next_WithTheSameSeed_ReturnsTheSameBriefs()
    {
        Take(seed: 42, 30).Should().Equal(Take(seed: 42, 30));
    }
}
