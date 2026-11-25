using System.Data.Common;
using Biergarten.Api.Features.Locations.Dtos;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Locations.Repository;

/// <summary>
///     Implements location persistence with Dapper.
/// </summary>
public class LocationRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        ILocationRepository
{
    private const string CityDtoSelect = """
        SELECT
            cd.CityID AS CityId,
            cd.CityName,
            cd.StateProvinceName,
            cd.ISO3166_2 AS StateProvinceCode,
            cd.CountryName,
            cd.ISO3166_1 AS CountryCode,
            COUNT(bpl.BreweryPostLocationID) AS BreweryCount
        FROM Geolocation.CityDetail cd
        LEFT JOIN Brewery.BreweryPostLocation bpl ON bpl.CityID = cd.CityID
        """;

    private const string CityDtoGroupBy = """
        GROUP BY cd.CityID, cd.CityName, cd.StateProvinceName, cd.ISO3166_2, cd.CountryName, cd.ISO3166_1
        """;

    /// <inheritdoc />
    public async Task<CityDto?> GetCityByIdAsync(
        Guid cityId,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<CityDto>(
            new CommandDefinition(
                $"""
                {CityDtoSelect}
                WHERE cd.CityID = @CityId
                {CityDtoGroupBy}
                """,
                new { CityId = cityId },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<IEnumerable<CityDto>> GetAllCitiesAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryAsync<CityDto>(
            new CommandDefinition(
                $"""
                {CityDtoSelect}
                {CityDtoGroupBy}
                ORDER BY cd.CityName
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY
                """,
                new { Offset = offset ?? 0, Limit = limit ?? int.MaxValue },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<Guid?> GetCountryIdAsync(
        string isoCode,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.ExecuteScalarAsync<Guid?>(
            new CommandDefinition(
                """
                SELECT CountryID
                FROM Geolocation.Country
                WHERE ISO3166_1 = @ISO3166_1
                """,
                new { ISO3166_1 = isoCode },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<Guid> CreateCountryAsync(
        string countryName,
        string isoCode,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.ExecuteScalarAsync<Guid>(
            new CommandDefinition(
                """
                INSERT INTO Geolocation.Country (CountryName, ISO3166_1)
                OUTPUT INSERTED.CountryID
                VALUES (@CountryName, @ISO3166_1)
                """,
                new { CountryName = countryName, ISO3166_1 = isoCode },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<Guid?> GetStateProvinceIdAsync(
        string isoCode,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.ExecuteScalarAsync<Guid?>(
            new CommandDefinition(
                """
                SELECT StateProvinceID
                FROM Geolocation.StateProvince
                WHERE ISO3166_2 = @ISO3166_2
                """,
                new { ISO3166_2 = isoCode },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<Guid> CreateStateProvinceAsync(
        string stateProvinceName,
        string isoCode,
        Guid countryId,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.ExecuteScalarAsync<Guid>(
            new CommandDefinition(
                """
                INSERT INTO Geolocation.StateProvince (StateProvinceName, ISO3166_2, CountryID)
                OUTPUT INSERTED.StateProvinceID
                VALUES (@StateProvinceName, @ISO3166_2, @CountryId)
                """,
                new
                {
                    StateProvinceName = stateProvinceName,
                    ISO3166_2 = isoCode,
                    CountryId = countryId,
                },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<Guid?> GetCityIdAsync(
        string cityName,
        string stateProvinceIsoCode,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.ExecuteScalarAsync<Guid?>(
            new CommandDefinition(
                """
                SELECT c.CityID
                FROM Geolocation.City c
                INNER JOIN Geolocation.StateProvince sp ON sp.StateProvinceID = c.StateProvinceID
                WHERE c.CityName = @CityName AND sp.ISO3166_2 = @StateProvinceCode
                """,
                new { CityName = cityName, StateProvinceCode = stateProvinceIsoCode },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<Guid> CreateCityAsync(
        string cityName,
        Guid stateProvinceId,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.ExecuteScalarAsync<Guid>(
            new CommandDefinition(
                """
                INSERT INTO Geolocation.City (StateProvinceID, CityName)
                OUTPUT INSERTED.CityID
                VALUES (@StateProvinceId, @CityName)
                """,
                new { StateProvinceId = stateProvinceId, CityName = cityName },
                cancellationToken: cancellationToken
            )
        );
    }
}
