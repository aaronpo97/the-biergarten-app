using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Data.DependencyInjection;

/// <summary>Adds the database connection service to the dependency-injection container.</summary>
public static class DatabaseConnectionServiceCollectionExtensions
{
    /// <summary>
    ///     Registers <see cref="DefaultSqlConnectionFactory" /> as a singleton
    ///     <see cref="ISqlConnectionFactory" />.
    /// </summary>
    public static IServiceCollection AddDatabaseConnection(this IServiceCollection services)
    {
        services.AddSingleton<ISqlConnectionFactory, DefaultSqlConnectionFactory>();
        return services;
    }
}
