using Biergarten.Api.Domain.Exceptions;
using Biergarten.Configuration;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Api.Features.Breweries.Selection;

/// <summary>
///     The settings for the featured-brewery selection.
/// </summary>
/// <param name="Strategy">The key of the registered selection strategy.</param>
/// <param name="CooldownDays">
///     The number of days for which a featured brewery is not selected again. If each brewery is in
///     cooldown, the selection takes the least recently featured one.
/// </param>
public record FeaturedBrewerySelectionOptions(string Strategy, int CooldownDays)
{
    private const int DefaultCooldownDays = 7;
    private const int MaxCooldownDays = 30;

    /// <summary>Reads and validates the settings.</summary>
    /// <remarks>An absent setting gets its documented default.</remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConfigurationException">
    ///     Thrown when the strategy name is unknown, or if the cooldown is not from 1 to 30.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the cooldown is not a whole number.
    /// </exception>
    public static FeaturedBrewerySelectionOptions FromConfiguration(IConfiguration configuration)
    {
        string strategy =
            configuration[ConfigurationKeys.FeaturedBrewerySelectionStrategy]
            ?? RandomSelection.Name;
        if (strategy != RandomSelection.Name)
            throw new ConfigurationException(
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
            : throw new ConfigurationException(
                $"The {ConfigurationKeys.FeaturedBreweryCooldownDays} environment variable is set to '{cooldownDays}'. It must be from 1 to {MaxCooldownDays}."
            );
    }
}
