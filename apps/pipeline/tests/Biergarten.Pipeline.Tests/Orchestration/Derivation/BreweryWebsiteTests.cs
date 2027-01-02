using AwesomeAssertions;
using Biergarten.Pipeline.Orchestration.Derivation;

namespace Biergarten.Pipeline.Tests.Orchestration.Derivation;

public class BreweryWebsiteTests
{
    [Theory]
    [InlineData("Harbourwall Brewing", "https://harbourwall-brewing.example.com")]
    [InlineData("  Café d'Été & Sons! ", "https://cafe-d-ete-sons.example.com")]
    public void For_ReturnsAReservedExampleAddress(string name, string website) =>
        BreweryWebsite.For(name).Should().Be(website);

    [Fact]
    public void For_LongName_KeepsTheHostLabelInsideTheDnsLimit() =>
        BreweryWebsite
            .For(new string('a', 62) + " brewery")
            .Should()
            .Be($"https://{new string('a', 62)}.example.com");

    [Fact]
    public void For_NameWithNoAsciiLetterOrDigit_Throws()
    {
        Action act = () => BreweryWebsite.For("麦酒");

        act.Should().Throw<InvalidOperationException>().WithMessage("*麦酒*");
    }
}
