using System.Reflection;
using API.Core.Authentication;
using Configuration;
using Database.Connection.DependencyInjection;
using Features.Breweries.Controllers;
using Features.Breweries.DependencyInjection;
using Features.Emails.DependencyInjection;
using Features.Emails.Services;
using Features.Locations.Controllers;
using Features.Locations.DependencyInjection;
using Features.PhotoUpload.Commands.UploadPhoto;
using Features.PhotoUpload.DependencyInjection;
using Features.Users.Controllers;
using Features.Users.DependencyInjection;
using FluentValidation;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.OpenApi.Models;
using Shared.Application.Behaviors;

namespace API.Core;

internal static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApiControllers() =>
            services
                .AddControllers(options => options.Filters.Add<GlobalExceptionFilter>())
                .AddApplicationPart(typeof(BreweryController).Assembly)
                .AddApplicationPart(typeof(AuthController).Assembly)
                .AddApplicationPart(typeof(CityController).Assembly)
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

            Assembly[] sliceAssemblies =
            [
                typeof(Program).Assembly,
                typeof(BreweryController).Assembly,
                typeof(AuthController).Assembly,
                typeof(UploadPhotoCommand).Assembly,
            ];

            services.AddOpenApi();
            foreach (Assembly assembly in sliceAssemblies)
                services.AddValidatorsFromAssembly(assembly);

            services.AddMediatR(cfg =>
            {
                foreach (Assembly assembly in sliceAssemblies)
                    cfg.RegisterServicesFromAssembly(assembly);

                cfg.RegisterServicesFromAssembly(typeof(IEmailDispatcher).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(CityController).Assembly);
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

        public IServiceCollection AddFeatureModules() =>
            services
                .AddDatabaseConnection()
                .AddFeaturesBreweries()
                .AddFeaturesUsers()
                .AddFeaturesEmails()
                .AddFeaturesPhotoUpload()
                .AddFeaturesLocations();

        public IServiceCollection AddCoreInfrastructure() =>
            services.AddScoped<GlobalExceptionFilter>();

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
