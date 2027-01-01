using Biergarten.Api.EmailTemplates.Rendering;
using Biergarten.Api.Features.Emails.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Features.Emails.DependencyInjection;

/// <summary>Adds Emails feature services to the dependency-injection container.</summary>
public static class FeaturesEmailsServiceCollectionExtensions
{
    /// <summary>
    ///     Registers the SMTP email provider, the template renderer and
    ///     <see cref="IEmailDispatcher" />.
    /// </summary>
    public static IServiceCollection AddFeaturesEmails(this IServiceCollection services)
    {
        services.AddScoped<IEmailProvider, SmtpEmailProvider>();
        services.AddScoped<IEmailTemplateProvider, EmailTemplateProvider>();
        services.AddScoped<IEmailDispatcher, EmailDispatcher>();
        return services;
    }
}
