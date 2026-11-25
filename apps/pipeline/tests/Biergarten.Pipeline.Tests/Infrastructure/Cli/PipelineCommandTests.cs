using System.CommandLine;
using AwesomeAssertions;
using Biergarten.Pipeline.Infrastructure.Cli;
using Biergarten.Pipeline.Infrastructure.Options;

namespace Biergarten.Pipeline.Tests.Infrastructure.Cli;

public class PipelineCommandTests
{
    private static (ApplicationOptions? Options, string? Error) Bind(params string[] args) =>
        PipelineCommand.Bind(PipelineCommand.Create().Parse(args));

    [Fact]
    public void Bind_WithoutBeersPerBrewery_DefaultsToThree()
    {
        (ApplicationOptions? options, string? error) = Bind("--mocked");

        error.Should().BeNull();
        options!.Pipeline.BeersPerBrewery.Should().Be(3);
    }

    [Fact]
    public void Bind_WithBeersPerBrewery_PassesItThrough()
    {
        (ApplicationOptions? options, string? error) = Bind("--mocked", "--beers-per-brewery", "5");

        error.Should().BeNull();
        options!.Pipeline.BeersPerBrewery.Should().Be(5);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-2")]
    public void Bind_WithNonPositiveBeersPerBrewery_ReturnsTheNamedError(string value)
    {
        (ApplicationOptions? options, string? error) = Bind(
            "--mocked",
            "--beers-per-brewery",
            value
        );

        options.Should().BeNull();
        error.Should().Be("--beers-per-brewery must be at least 1");
    }
}
