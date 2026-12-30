using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Commands;
using Biergarten.Configuration;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Api.Features.Tests.Breweries.Commands;

public class FoundingYearOptionsTests
{
    private static IConfiguration With(string? value) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    [ConfigurationKeys.BreweryMaxFoundingYearsAhead] = value,
                }
            )
            .Build();

    [Theory]
    [InlineData(null, 4)]
    [InlineData("0", 0)]
    [InlineData("100", 100)]
    public void FromConfiguration_ReturnsTheSettingOrTheDefault(string? value, int expected) =>
        FoundingYearOptions.FromConfiguration(With(value)).MaximumYearsAhead.Should().Be(expected);

    [Theory]
    [InlineData("-1")]
    [InlineData("101")]
    public void FromConfiguration_OutOfRange_Throws(string value)
    {
        Action act = () => FoundingYearOptions.FromConfiguration(With(value));

        act.Should().Throw<ConfigurationException>();
    }

    [Fact]
    public void FromConfiguration_NotAWholeNumber_Throws()
    {
        Action act = () => FoundingYearOptions.FromConfiguration(With("four"));

        act.Should().Throw<InvalidOperationException>();
    }
}
