using Biergarten.Api.Features.Locations.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Features.Locations.DependencyInjection;

/// <summary>Adds Locations feature services to the dependency-injection container.</summary>
public static class FeaturesLocationsServiceCollectionExtensions
{
    public static IServiceCollection AddFeaturesLocations(this IServiceCollection services)
    {
        services.AddScoped<ILocationRepository, LocationRepository>();
        return services;
    }
}
