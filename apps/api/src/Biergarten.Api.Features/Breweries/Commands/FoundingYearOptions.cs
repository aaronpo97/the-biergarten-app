using Biergarten.Api.Domain.Exceptions;
using Biergarten.Configuration;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Api.Features.Breweries.Commands;

/// <summary>
///     The settings for the founding year of a brewery.
/// </summary>
/// <param name="MaximumYearsAhead">
///     The number of years after the current year that a founding year can be.
/// </param>
public record FoundingYearOptions(int MaximumYearsAhead)
{
    private const int DefaultYearsAhead = 4;
    private const int YearsAheadLimit = 100;

    /// <summary>Reads and validates the settings.</summary>
    /// <remarks>An absent setting gets its documented default.</remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConfigurationException">
    ///     Thrown when the number of years is not from 0 to 100.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the number of years is not a whole number.
    /// </exception>
    public static FoundingYearOptions FromConfiguration(IConfiguration configuration)
    {
        if (configuration[ConfigurationKeys.BreweryMaxFoundingYearsAhead] is null)
            return new(DefaultYearsAhead);

        int years = ConfigurationHelpers.GetIntKeyOrThrow(
            configuration,
            ConfigurationKeys.BreweryMaxFoundingYearsAhead
        );

        return years is >= 0 and <= YearsAheadLimit
            ? new(years)
            : throw new ConfigurationException(
                $"The {ConfigurationKeys.BreweryMaxFoundingYearsAhead} environment variable is set to '{years}'. It must be from 0 to {YearsAheadLimit}."
            );
    }
}
