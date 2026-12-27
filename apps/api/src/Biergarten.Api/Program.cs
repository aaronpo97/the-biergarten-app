using Biergarten.Api.Features.Common;

namespace Biergarten.Api;

internal class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Logging.ClearProviders().AddConsole();

        builder
            .Services.AddApiControllers()
            .AddPersistentDataProtection(builder.Configuration["DATAPROTECTION_KEYS_PATH"])
            .AddValidationAndMediatR()
            .AddApplicationServices()
            .AddFeatureModules(builder.Configuration)
            .AddCoreInfrastructure()
            .AddJwtAuthentication(builder.Configuration);

        if (!builder.Environment.IsProduction())
            builder.Logging.AddDebug();

        WebApplication app = builder.Build();

        if (!app.Environment.IsProduction())
        {
            app.UseSwagger().UseSwaggerUI();
        }

        app.UseHttpsRedirection().UseAuthentication().UseAuthorization();

        app.MapOpenApi();
        app.MapHealthChecks("/health");
        app.MapControllers();

        if (app.Environment.IsEnvironment("Testing"))
            app.MapTestOnlyEndpoints();

        // Easter egg, carried over from earlier versions of the Biergarten App.
        app.Map(
                "/teapot",
                () =>
                    Results.Json(
                        new ResponseBody
                        {
                            Message =
                                "I'm a little teapot, short and stout. Here is my handle, here is my spout!",
                        },
                        statusCode: 418
                    )
            )
            .ExcludeFromDescription();

        app.MapFallback(() =>
                Results.NotFound(
                    new ResponseBody { Message = "Are you lost? That route does not exist." }
                )
            )
            .ExcludeFromDescription();

        app.Services.GetRequiredService<IHostApplicationLifetime>()
            .ApplicationStopping.Register(() =>
            {
                app.Logger.LogInformation("Application is shutting down gracefully...");
            });

        app.Run();
    }
}
