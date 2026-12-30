using System.Data.Common;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Implements brewery-type reads with Dapper.
/// </summary>
public class BreweryTypeRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IBreweryTypeRepository
{
    /// <inheritdoc />
    public async Task<IEnumerable<BreweryTypeDto>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryAsync<BreweryTypeDto>(
            new CommandDefinition(
                """
                SELECT [BreweryTypeID] AS [BreweryTypeId], [Description]
                FROM [Brewery].[BreweryType]
                ORDER BY [Description];
                """,
                cancellationToken: cancellationToken
            )
        );
    }
}
