using Biergarten.Api.Features.Breweries.BackgroundServices;
using Biergarten.Api.Features.Breweries.Commands;
using Biergarten.Api.Features.Breweries.Repository;
using Biergarten.Api.Features.Breweries.Selection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Features.Breweries.DependencyInjection;

/// <summary>
///     Adds Breweries feature services to the dependency-injection container.
/// </summary>
public static class FeaturesBreweriesServiceCollectionExtensions
{
    /// <summary>
    ///     Registers the repository and background services used by the Breweries feature.
    /// </summary>
    /// <returns>The supplied service collection.</returns>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConfigurationException">
    ///     Thrown if a brewery setting is out of range or unknown.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown if a numeric brewery setting is not a whole number.
    /// </exception>
    public static IServiceCollection AddFeaturesBreweries(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        FeaturedBrewerySelectionOptions selection =
            FeaturedBrewerySelectionOptions.FromConfiguration(configuration);

        FeaturedBreweryRotationOptions rotation = FeaturedBreweryRotationOptions.FromConfiguration(
            configuration
        );

        services.AddScoped<IBreweryRepository, BreweryRepository>();
        services.AddScoped<IBreweryListRepository, BreweryListRepository>();
        services.AddScoped<IBreweryLocationRepository, BreweryLocationRepository>();
        services.AddScoped<IFeaturedBreweryRepository, FeaturedBreweryRepository>();
        services.AddScoped<IBreweryRatingRepository, BreweryRatingRepository>();
        services.AddScoped<IBreweryTypeRepository, BreweryTypeRepository>();
        services.AddSingleton(FoundingYearOptions.FromConfiguration(configuration));
        services.AddSingleton(selection);
        services.AddSingleton(rotation);
        services.AddKeyedScoped<IFeaturedBrewerySelectionStrategy, RandomSelection>(
            RandomSelection.Name
        );
        services.AddScoped(provider =>
            provider.GetRequiredKeyedService<IFeaturedBrewerySelectionStrategy>(selection.Strategy)
        );
        services.AddHostedService<FeaturedBreweryBackgroundService>();
        return services;
    }
}
