using Biergarten.Configuration;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Api.Features.Breweries.BackgroundServices;

/// <summary>
///     The settings for the featured-brewery rotation.
/// </summary>
/// <param name="StartupMaxRetries">
///     The number of times that a failed startup run is tried again.
/// </param>
public record FeaturedBreweryRotationOptions(int StartupMaxRetries)
{
    private const int RetryLimit = 5;

    /// <summary>
    ///     Reads and validates the settings. An absent setting gets its documented default.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    ///     Thrown if the retry count is not a whole number from 0 to 5.
    /// </exception>
    public static FeaturedBreweryRotationOptions FromConfiguration(IConfiguration configuration)
    {
        if (configuration[ConfigurationKeys.FeaturedBreweryStartupMaxRetries] is null)
            return new(RetryLimit);

        int retries = ConfigurationHelpers.GetIntKeyOrThrow(
            configuration,
            ConfigurationKeys.FeaturedBreweryStartupMaxRetries
        );

        return retries is >= 0 and <= RetryLimit
            ? new(retries)
            : throw new InvalidOperationException(
                $"The {ConfigurationKeys.FeaturedBreweryStartupMaxRetries} environment variable is set to '{retries}'. It must be from 0 to {RetryLimit}."
            );
    }
}
