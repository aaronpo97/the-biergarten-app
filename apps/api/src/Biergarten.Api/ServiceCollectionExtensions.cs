using System.Reflection;
using Biergarten.Api.Authentication;
using Biergarten.Api.Features.Beers.DependencyInjection;
using Biergarten.Api.Features.Breweries.Controllers;
using Biergarten.Api.Features.Breweries.DependencyInjection;
using Biergarten.Api.Features.Common.Behaviors;
using Biergarten.Api.Features.Emails.DependencyInjection;
using Biergarten.Api.Features.Locations.DependencyInjection;
using Biergarten.Api.Features.PhotoUpload.DependencyInjection;
using Biergarten.Api.Features.Users.DependencyInjection;
using Biergarten.Configuration;
using Biergarten.Data.DependencyInjection;
using FluentValidation;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi.Models;

namespace Biergarten.Api;

internal static class ServiceCollectionExtensions
{
    /// <summary>The assembly that holds every feature slice (the <c>Features</c> project).</summary>
    private static readonly Assembly FeaturesAssembly = typeof(BreweryController).Assembly;

    /// <summary>
    ///     The assemblies scanned for FluentValidation validators and MediatR handlers. One list
    ///     serves both scans, so a validator added to any slice is registered with its handler.
    /// </summary>
    internal static readonly Assembly[] SliceAssemblies =
    [
        typeof(Program).Assembly,
        FeaturesAssembly,
    ];

    extension(IServiceCollection services)
    {
        public IServiceCollection AddApiControllers() =>
            services
                .AddControllers(options => options.Filters.Add<GlobalExceptionFilter>())
                .AddApplicationPart(FeaturesAssembly)
                .Services;

        public IServiceCollection AddPersistentDataProtection(string? keysPath)
        {
            if (!string.IsNullOrWhiteSpace(keysPath))
                services
                    .AddDataProtection()
                    .SetApplicationName("Biergarten")
                    .PersistKeysToFileSystem(new DirectoryInfo(keysPath));

            return services;
        }

        public IServiceCollection AddValidationAndMediatR()
        {
            services
                .AddOptions<PerformanceLoggingOptions>()
                .BindConfiguration(PerformanceLoggingOptions.SectionName);

            services.AddOpenApi();
            foreach (Assembly assembly in SliceAssemblies)
                services.AddValidatorsFromAssembly(assembly);

            services.AddMediatR(cfg =>
            {
                foreach (Assembly assembly in SliceAssemblies)
                    cfg.RegisterServicesFromAssembly(assembly);

                cfg.AddOpenBehavior(typeof(UnhandledExceptionLoggingBehavior<,>));
                cfg.AddOpenBehavior(typeof(PerformanceLoggingBehavior<,>));
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            return services;
        }

        public IServiceCollection AddApplicationServices()
        {
            services
                .AddEndpointsApiExplorer()
                .AddSwaggerGen(options =>
                {
                    options.AddSecurityDefinition(
                        "Bearer",
                        new OpenApiSecurityScheme
                        {
                            Name = "Authorization",
                            Type = SecuritySchemeType.Http,
                            Scheme = "Bearer",
                            BearerFormat = "JWT",
                            In = ParameterLocation.Header,
                            Description = "Enter a JWT access token.",
                        }
                    );
                    options.AddSecurityRequirement(
                        new OpenApiSecurityRequirement
                        {
                            {
                                new OpenApiSecurityScheme
                                {
                                    Reference = new OpenApiReference
                                    {
                                        Type = ReferenceType.SecurityScheme,
                                        Id = "Bearer",
                                    },
                                },
                                []
                            },
                        }
                    );
                });

            services.AddHealthChecks();
            return services;
        }

        public IServiceCollection AddFeatureModules(IConfiguration configuration) =>
            services
                .AddDatabaseConnection()
                .AddFeaturesBreweries(configuration)
                .AddFeaturesBeers()
                .AddFeaturesUsers()
                .AddFeaturesEmails()
                .AddFeaturesPhotoUpload()
                .AddFeaturesLocations();

        public IServiceCollection AddCoreInfrastructure()
        {
            services.AddScoped<GlobalExceptionFilter>();
            services.TryAddSingleton(TimeProvider.System);
            return services;
        }

        public IServiceCollection AddJwtAuthentication(IConfiguration configuration)
        {
            string? secret = configuration[ConfigurationKeys.AccessTokenSecret];

            services
                .AddAuthentication("JWT")
                .AddScheme<JwtAuthenticationOptions, JwtAuthenticationHandler>(
                    "JWT",
                    options => options.Secret = secret
                );

            services.AddAuthorization();
            return services;
        }
    }
}
