using Biergarten.Configuration;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Api.Features.Breweries.Selection;

/// <summary>
///     The settings for the featured-brewery selection.
/// </summary>
/// <param name="Strategy">The key of the registered selection strategy.</param>
/// <param name="CooldownDays">
///     The number of days for which a featured brewery is not selected again. If each brewery is
///     in cooldown, the selection takes the least recently featured one.
/// </param>
public record FeaturedBrewerySelectionOptions(string Strategy, int CooldownDays)
{
    private const int DefaultCooldownDays = 7;
    private const int MaxCooldownDays = 30;

    /// <summary>
    ///     Reads and validates the settings. An absent setting gets its documented default.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    ///     Thrown if the strategy name is unknown, or if the cooldown is not a whole number from 1
    ///     to 30.
    /// </exception>
    public static FeaturedBrewerySelectionOptions FromConfiguration(IConfiguration configuration)
    {
        string strategy =
            configuration[ConfigurationKeys.FeaturedBrewerySelectionStrategy]
            ?? RandomSelection.Name;
        if (strategy != RandomSelection.Name)
            throw new InvalidOperationException(
                $"The {ConfigurationKeys.FeaturedBrewerySelectionStrategy} environment variable is set to '{strategy}', which is not a known strategy. Use '{RandomSelection.Name}'."
            );

        if (configuration[ConfigurationKeys.FeaturedBreweryCooldownDays] is null)
            return new(strategy, DefaultCooldownDays);

        int cooldownDays = ConfigurationHelpers.GetIntKeyOrThrow(
            configuration,
            ConfigurationKeys.FeaturedBreweryCooldownDays
        );

        return cooldownDays is >= 1 and <= MaxCooldownDays
            ? new(strategy, cooldownDays)
            : throw new InvalidOperationException(
                $"The {ConfigurationKeys.FeaturedBreweryCooldownDays} environment variable is set to '{cooldownDays}'. It must be from 1 to {MaxCooldownDays}."
            );
    }
}
