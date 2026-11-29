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

    [Fact]
    public void Bind_WithoutSamplingFlags_LeavesThemUnset()
    {
        (ApplicationOptions? options, string? error) = Bind("--mocked");

        error.Should().BeNull();
        options!.Generator.Temperature.Should().BeNull();
        options.Generator.TopP.Should().BeNull();
    }

    [Fact]
    public void Bind_WithSamplingFlags_PassesThemThrough()
    {
        (ApplicationOptions? options, string? error) = Bind(
            "--mocked",
            "--temperature",
            "0.7",
            "--top-p",
            "0.9"
        );

        error.Should().BeNull();
        options!.Generator.Temperature.Should().Be(0.7f);
        options.Generator.TopP.Should().Be(0.9f);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1.5")]
    public void Bind_WithTopPOutsideItsRange_ReturnsTheNamedError(string value)
    {
        (ApplicationOptions? options, string? error) = Bind("--mocked", "--top-p", value);

        options.Should().BeNull();
        error.Should().Be("--top-p must be in (0, 1]");
    }

    [Fact]
    public void Bind_WithNegativeTemperature_ReturnsTheNamedError()
    {
        (ApplicationOptions? options, string? error) = Bind("--mocked", "--temperature", "-0.1");

        options.Should().BeNull();
        error.Should().Be("--temperature must be 0 or more");
    }
}
