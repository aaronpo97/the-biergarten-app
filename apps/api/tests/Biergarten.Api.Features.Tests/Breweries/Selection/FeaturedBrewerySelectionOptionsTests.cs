using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.BackgroundServices;
using Biergarten.Api.Features.Breweries.DependencyInjection;
using Biergarten.Api.Features.Breweries.Repository;
using Biergarten.Api.Features.Breweries.Selection;
using Biergarten.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Selection;

public class FeaturedBrewerySelectionOptionsTests
{
    private static IConfiguration Configuration(string key = "unused", string? value = null) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { [key] = value })
            .Build();

    [Fact]
    public void AbsentSettings_GetTheDefaults()
    {
        FeaturedBrewerySelectionOptions
            .FromConfiguration(Configuration())
            .Should()
            .Be(new FeaturedBrewerySelectionOptions("Random", 7));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(30)]
    public void CooldownAtALimit_IsAccepted(int days)
    {
        FeaturedBrewerySelectionOptions
            .FromConfiguration(
                Configuration(ConfigurationKeys.FeaturedBreweryCooldownDays, days.ToString())
            )
            .CooldownDays.Should()
            .Be(days);
    }

    [Theory]
    [InlineData(ConfigurationKeys.FeaturedBreweryCooldownDays, "0")]
    [InlineData(ConfigurationKeys.FeaturedBreweryCooldownDays, "31")]
    [InlineData(ConfigurationKeys.FeaturedBrewerySelectionStrategy, "Manual")]
    [InlineData(ConfigurationKeys.FeaturedBrewerySelectionStrategy, "")]
    [InlineData(ConfigurationKeys.FeaturedBreweryStartupMaxRetries, "-1")]
    [InlineData(ConfigurationKeys.FeaturedBreweryStartupMaxRetries, "6")]
    public void InvalidSetting_StopsTheRegistrationAndNamesTheSetting(string key, string value)
    {
        Action register = () =>
            new ServiceCollection().AddFeaturesBreweries(Configuration(key, value));

        register.Should().Throw<ConfigurationException>().WithMessage($"*{key}*");
    }

    /// <summary><c>ConfigurationHelpers</c> rejects these values before the range check.</summary>
    [Theory]
    [InlineData(ConfigurationKeys.FeaturedBreweryCooldownDays, "1.5")]
    [InlineData(ConfigurationKeys.FeaturedBreweryCooldownDays, "")]
    [InlineData(ConfigurationKeys.FeaturedBreweryStartupMaxRetries, "")]
    public void NonNumericSetting_StopsTheRegistrationAndNamesTheSetting(string key, string value)
    {
        Action register = () =>
            new ServiceCollection().AddFeaturesBreweries(Configuration(key, value));

        register.Should().Throw<InvalidOperationException>().WithMessage($"*{key}*");
    }

    [Theory]
    [InlineData(null, 5)]
    [InlineData("0", 0)]
    [InlineData("5", 5)]
    public void StartupRetries_AreReadOrGetTheDefault(string? value, int expected)
    {
        FeaturedBreweryRotationOptions
            .FromConfiguration(
                Configuration(ConfigurationKeys.FeaturedBreweryStartupMaxRetries, value)
            )
            .StartupMaxRetries.Should()
            .Be(expected);
    }

    [Fact]
    public void ConfiguredStrategy_ResolvesByKey()
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddFeaturesBreweries(Configuration())
            .AddScoped(_ => Mock.Of<IFeaturedBreweryRepository>())
            .BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();

        scope
            .ServiceProvider.GetRequiredService<IFeaturedBrewerySelectionStrategy>()
            .Should()
            .BeOfType<RandomSelection>();
    }
}
