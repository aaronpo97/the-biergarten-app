using Biergarten.Api.Features.Breweries.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Features.Breweries.DependencyInjection;

/// <summary>
///     Adds Breweries feature services to the dependency-injection container.
/// </summary>
public static class FeaturesBreweriesServiceCollectionExtensions
{
    /// <summary>
    ///     Registers the repository services used by the Breweries feature.
    /// </summary>
    /// <returns>The supplied service collection.</returns>
    public static IServiceCollection AddFeaturesBreweries(this IServiceCollection services)
    {
        services.AddScoped<IBreweryRepository, BreweryRepository>();
        services.AddScoped<IBreweryListRepository, BreweryListRepository>();
        services.AddScoped<IBreweryLocationRepository, BreweryLocationRepository>();
        services.AddScoped<IFeaturedBreweryRepository, FeaturedBreweryRepository>();
        services.AddScoped<IBreweryRatingRepository, BreweryRatingRepository>();
        return services;
    }
}
