using Biergarten.Api.Features.PhotoUpload.Repository;
using Biergarten.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Features.PhotoUpload.DependencyInjection;

/// <summary>Adds PhotoUpload feature services to the dependency-injection container.</summary>
public static class FeaturesPhotoUploadServiceCollectionExtensions
{
    /// <summary>
    ///     Registers <see cref="IPhotoUploadRepository" /> and <see cref="IFileStorageProvider" />.
    /// </summary>
    public static IServiceCollection AddFeaturesPhotoUpload(this IServiceCollection services)
    {
        services
            .AddScoped<IPhotoUploadRepository, PhotoUploadRepository>()
            .AddSingleton<IFileStorageProvider, S3FileStorageProvider>();
        return services;
    }
}
