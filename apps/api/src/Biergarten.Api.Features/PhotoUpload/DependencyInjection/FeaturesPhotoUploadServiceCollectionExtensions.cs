using Biergarten.Api.Features.PhotoUpload.Repository;
using Biergarten.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Features.PhotoUpload.DependencyInjection;

/// <summary>Registers the services required by the PhotoUpload feature.</summary>
public static class FeaturesPhotoUploadServiceCollectionExtensions
{
    /// <summary>
    ///     Registers <see cref="IPhotoUploadRepository" /> and <see cref="IFileStorageProvider" />
    ///     and their implementations.
    /// </summary>
    /// <returns><paramref name="services" />, for chaining.</returns>
    public static IServiceCollection AddFeaturesPhotoUpload(this IServiceCollection services)
    {
        services
            .AddScoped<IPhotoUploadRepository, PhotoUploadRepository>()
            .AddSingleton<IFileStorageProvider, S3FileStorageProvider>();
        return services;
    }
}
