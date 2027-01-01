using Biergarten.Api;
using Biergarten.Api.Features.Emails.Services;
using Biergarten.Api.Specs.Mocks;
using Biergarten.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Biergarten.Api.Specs;

internal class TestApiFactory(TimeProvider? clock = null) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            ServiceDescriptor? emailProviderDescriptor = services.SingleOrDefault(d =>
                d.ServiceType == typeof(IEmailProvider)
            );

            if (emailProviderDescriptor != null)
                services.Remove(emailProviderDescriptor);

            services.AddScoped<IEmailProvider, MockEmailProvider>();

            ServiceDescriptor? emailDispatcherDescriptor = services.SingleOrDefault(d =>
                d.ServiceType == typeof(IEmailDispatcher)
            );

            if (emailDispatcherDescriptor != null)
                services.Remove(emailDispatcherDescriptor);

            // The dispatcher is a singleton, so that a scenario can read and configure the instance
            // that the application uses.
            services.AddSingleton<IEmailDispatcher, MockEmailDispatcher>();

            ServiceDescriptor? fileStorageDescriptor = services.SingleOrDefault(d =>
                d.ServiceType == typeof(IFileStorageProvider)
            );

            if (fileStorageDescriptor != null)
                services.Remove(fileStorageDescriptor);

            services.AddSingleton<IFileStorageProvider, MockFileStorageProvider>();

            if (clock is not null)
                services.Replace(ServiceDescriptor.Singleton(clock));

            // The rotation writes to the database, so it does not run in the specs.
            services.Remove(
                services.Single(d =>
                    d.ServiceType == typeof(IHostedService)
                    && d.ImplementationType?.Name == "FeaturedBreweryBackgroundService"
                )
            );
        });
    }
}
