using Biergarten.Api.Features.Beers.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Features.Beers.DependencyInjection;

/// <summary>
///     Adds Beers feature services to the dependency-injection container.
/// </summary>
public static class FeaturesBeersServiceCollectionExtensions
{
    /// <summary>
    ///     Registers the repository services used by the Beers feature.
    /// </summary>
    /// <returns>The supplied service collection.</returns>
    public static IServiceCollection AddFeaturesBeers(this IServiceCollection services)
    {
        services.AddScoped<IBeerRepository, BeerRepository>();
        services.AddScoped<IBeerCommentRepository, BeerCommentRepository>();
        services.AddScoped<IBeerLikeRepository, BeerLikeRepository>();
        services.AddScoped<IBeerRatingRepository, BeerRatingRepository>();
        services.AddScoped<IBeerStyleRepository, BeerStyleRepository>();
        return services;
    }
}
