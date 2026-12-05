using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Implements brewery persistence with Dapper.
/// </summary>
/// <remarks>
///     Coordinate queries convert SQL Server <c>GEOGRAPHY</c> values to <c>varbinary(max)</c>
///     so Dapper can deserialize them as binary coordinate data.
/// </remarks>
public class BreweryRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IBreweryRepository
{
    private const int GeographySrid = 4326;

    private const string RatingSplitOn =
        "BreweryPostLocationID,CityID,StateProvinceID,CountryID,AverageRating";

    static BreweryRepository()
    {
        SqlMapper.AddTypeHandler(new CoordinateDataTypeHandler());
    }

    /// <inheritdoc />
    public async Task<BreweryPost?> GetByIdAsync(
        Guid id,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection();
        IEnumerable<BreweryPost> results = await connection.QueryAsync<
            BreweryPost,
            BreweryPostLocation,
            City,
            StateProvince,
            Country,
            RatingRow,
            BreweryPost
        >(
            new CommandDefinition(
                """
                SELECT
                    bp.BreweryPostID,
                    bp.PostedByID,
                    bp.BreweryName,
                    bp.Description,
                    bp.CreatedAt,
                    bp.UpdatedAt,
                    bp.RowVersion,
                    bpl.BreweryPostLocationID,
                    bpl.AddressLine1,
                    bpl.AddressLine2,
                    bpl.PostalCode,
                    CONVERT(varbinary(max), bpl.Coordinates) AS Coordinates,
                    cd.CityID,
                    cd.CityName,
                    cd.StateProvinceID,
                    cd.StateProvinceName,
                    cd.ISO3166_2 AS Iso31662,
                    cd.CountryID,
                    cd.CountryName,
                    cd.ISO3166_1 AS Iso31661,
                    pr.AverageRating,
                    pr.RatingCount,
                    ubr.Rating AS YourRating
                FROM Brewery.BreweryPost bp
                LEFT JOIN Brewery.BreweryPostLocation bpl ON bp.BreweryPostID = bpl.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON bpl.CityID = cd.CityID
                LEFT JOIN Brewery.BreweryPostAverageRating pr ON pr.BreweryPostID = bp.BreweryPostID
                LEFT JOIN Brewery.BreweryPostActiveRating ubr
                    ON ubr.BreweryPostID = bp.BreweryPostID
                    AND ubr.RatedByID = @RequestingUserId
                WHERE bp.BreweryPostID = @BreweryPostId
                """,
                new { BreweryPostId = id, RequestingUserId = requestingUserId },
                cancellationToken: cancellationToken
            ),
            MapBreweryRowWithRating,
            RatingSplitOn
        );

        return results.SingleOrDefault();
    }

    /// <inheritdoc />
    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await CreateConnection();
        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                "SELECT COUNT(*) FROM Brewery.BreweryPost",
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BreweryPost>> GetAllAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryAsync<
            BreweryPost,
            BreweryPostLocation,
            City,
            StateProvince,
            Country,
            RatingRow,
            BreweryPost
        >(
            new CommandDefinition(
                """
                SELECT
                    bp.BreweryPostID,
                    bp.PostedByID,
                    bp.BreweryName,
                    bp.Description,
                    bp.CreatedAt,
                    bp.UpdatedAt,
                    bp.RowVersion,
                    bpl.BreweryPostLocationID,
                    bpl.AddressLine1,
                    bpl.AddressLine2,
                    bpl.PostalCode,
                    CONVERT(varbinary(max), bpl.Coordinates) AS Coordinates,
                    cd.CityID,
                    cd.CityName,
                    cd.StateProvinceID,
                    cd.StateProvinceName,
                    cd.ISO3166_2 AS Iso31662,
                    cd.CountryID,
                    cd.CountryName,
                    cd.ISO3166_1 AS Iso31661,
                    pr.AverageRating,
                    pr.RatingCount
                FROM Brewery.BreweryPost bp
                LEFT JOIN Brewery.BreweryPostLocation bpl ON bp.BreweryPostID = bpl.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON bpl.CityID = cd.CityID
                LEFT JOIN Brewery.BreweryPostAverageRating pr ON pr.BreweryPostID = bp.BreweryPostID
                ORDER BY bp.CreatedAt DESC
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY
                """,
                new { Offset = offset ?? 0, Limit = limit ?? int.MaxValue },
                cancellationToken: cancellationToken
            ),
            MapBreweryRowWithRating,
            RatingSplitOn
        );
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BreweryPost>> GetAllLocationsWithinRange(
        CoordinateData coords,
        double rangeInMetres,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryAsync<
            BreweryPost,
            BreweryPostLocation,
            City,
            StateProvince,
            Country,
            DistanceRow,
            BreweryPost
        >(
            new CommandDefinition(
                """
                DECLARE @Origin geography = geography::Point(@Latitude, @Longitude, 4326);

                SELECT
                    bp.BreweryPostID,
                    bp.BreweryName,
                    bpl.BreweryPostLocationID,
                    bpl.AddressLine1,
                    bpl.AddressLine2,
                    bpl.PostalCode,
                    CONVERT(varbinary(max), bpl.Coordinates) AS Coordinates,
                    cd.CityID,
                    cd.CityName,
                    cd.StateProvinceID,
                    cd.StateProvinceName,
                    cd.ISO3166_2 AS Iso31662,
                    cd.CountryID,
                    cd.CountryName,
                    cd.ISO3166_1 AS Iso31661,
                    bpl.Coordinates.STDistance(@Origin) AS DistanceMetres
                FROM Brewery.BreweryPost bp
                INNER JOIN Brewery.BreweryPostLocation bpl ON bp.BreweryPostID = bpl.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON bpl.CityID = cd.CityID
                WHERE bpl.Coordinates IS NOT NULL
                  AND bpl.Coordinates.STDistance(@Origin) <= @RangeInMetres
                ORDER BY bpl.Coordinates.STDistance(@Origin) ASC
                """,
                new
                {
                    coords.Latitude,
                    coords.Longitude,
                    RangeInMetres = rangeInMetres,
                },
                cancellationToken: cancellationToken
            ),
            (post, location, city, stateProvince, country, distance) =>
                MapBreweryRowWithDistance(
                    post,
                    location,
                    city,
                    stateProvince,
                    country,
                    distance,
                    coords
                ),
            "BreweryPostLocationID,CityID,StateProvinceID,CountryID,DistanceMetres"
        );
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BreweryPost>> GetAllLocations(
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryAsync<
            BreweryPost,
            BreweryPostLocation,
            City,
            StateProvince,
            Country,
            RatingRow,
            BreweryPost
        >(
            new CommandDefinition(
                """
                SELECT
                    bp.BreweryPostID,
                    bp.BreweryName,
                    bpl.BreweryPostLocationID,
                    bpl.AddressLine1,
                    bpl.AddressLine2,
                    bpl.PostalCode,
                    CONVERT(varbinary(max), bpl.Coordinates) AS Coordinates,
                    cd.CityID,
                    cd.CityName,
                    cd.StateProvinceID,
                    cd.StateProvinceName,
                    cd.ISO3166_2 AS Iso31662,
                    cd.CountryID,
                    cd.CountryName,
                    cd.ISO3166_1 AS Iso31661,
                    pr.AverageRating,
                    pr.RatingCount
                FROM Brewery.BreweryPost bp
                INNER JOIN Brewery.BreweryPostLocation bpl ON bp.BreweryPostID = bpl.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON bpl.CityID = cd.CityID
                LEFT JOIN Brewery.BreweryPostAverageRating pr ON pr.BreweryPostID = bp.BreweryPostID
                WHERE bpl.Coordinates IS NOT NULL
                ORDER BY bp.BreweryPostID ASC
                """,
                cancellationToken: cancellationToken
            ),
            MapBreweryRowWithRating,
            RatingSplitOn
        );
    }

    /// <inheritdoc />
    public async Task<BreweryPost> UpdateAsync(
        BreweryPost brewery,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            IEnumerable<BreweryPost> rows = await connection.QueryAsync<
                BreweryPost,
                BreweryPostLocation,
                City,
                StateProvince,
                Country,
                RatingRow,
                BreweryPost
            >(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    UPDATE Brewery.BreweryPost
                    SET BreweryName = @BreweryName,
                        Description = @Description,
                        UpdatedAt = SYSUTCDATETIME()
                    WHERE BreweryPostID = @BreweryPostId
                      AND RowVersion = @RowVersion
                      AND (
                          @HasLocation = 0
                          OR EXISTS (SELECT 1 FROM Geolocation.City WHERE CityID = @CityId)
                      );

                    IF @@ROWCOUNT = 0
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1 FROM Brewery.BreweryPost WHERE BreweryPostID = @BreweryPostId
                        )
                            THROW 50404, 'Brewery not found.', 1;
                        IF @HasLocation = 1 AND NOT EXISTS (
                            SELECT 1 FROM Geolocation.City WHERE CityID = @CityId
                        )
                            THROW 50404, 'City not found.', 1;
                        THROW 50409, 'Brewery was modified by another request. Reload and try again.', 1;
                    END;

                    IF @HasLocation = 0
                        DELETE FROM Brewery.BreweryPostLocation
                        WHERE BreweryPostID = @BreweryPostId;
                    ELSE
                    BEGIN
                        UPDATE Brewery.BreweryPostLocation
                        SET CityID = @CityId,
                            AddressLine1 = @AddressLine1,
                            AddressLine2 = @AddressLine2,
                            PostalCode = @PostalCode,
                            Coordinates = CASE
                                WHEN @Latitude IS NULL THEN NULL
                                ELSE geography::Point(@Latitude, @Longitude, @Srid)
                            END
                        WHERE BreweryPostID = @BreweryPostId;

                        IF @@ROWCOUNT = 0
                            INSERT INTO Brewery.BreweryPostLocation
                                (BreweryPostLocationID,
                                 BreweryPostID,
                                 CityID,
                                 AddressLine1,
                                 AddressLine2,
                                 PostalCode,
                                 Coordinates)
                            VALUES
                                (@BreweryPostLocationId,
                                 @BreweryPostId,
                                 @CityId,
                                 @AddressLine1,
                                 @AddressLine2,
                                 @PostalCode,
                                 CASE
                                     WHEN @Latitude IS NULL THEN NULL
                                     ELSE geography::Point(@Latitude, @Longitude, @Srid)
                                 END);
                    END;

                    COMMIT;

                    SELECT
                        bp.BreweryPostID,
                        bp.PostedByID,
                        bp.BreweryName,
                        bp.Description,
                        bp.CreatedAt,
                        bp.UpdatedAt,
                        bp.RowVersion,
                        bpl.BreweryPostLocationID,
                        bpl.AddressLine1,
                        bpl.AddressLine2,
                        bpl.PostalCode,
                        CONVERT(varbinary(max), bpl.Coordinates) AS Coordinates,
                        cd.CityID,
                        cd.CityName,
                        cd.StateProvinceID,
                        cd.StateProvinceName,
                        cd.ISO3166_2 AS Iso31662,
                        cd.CountryID,
                        cd.CountryName,
                        cd.ISO3166_1 AS Iso31661,
                        pr.AverageRating,
                        pr.RatingCount,
                        CAST(NULL AS INT) AS YourRating
                    FROM Brewery.BreweryPost bp
                    LEFT JOIN Brewery.BreweryPostLocation bpl ON bp.BreweryPostID = bpl.BreweryPostID
                    LEFT JOIN Geolocation.CityDetail cd ON bpl.CityID = cd.CityID
                    LEFT JOIN Brewery.BreweryPostAverageRating pr ON pr.BreweryPostID = bp.BreweryPostID
                    WHERE bp.BreweryPostID = @BreweryPostId;
                    """,
                    new
                    {
                        brewery.BreweryPostId,
                        brewery.BreweryName,
                        brewery.Description,
                        brewery.RowVersion,
                        HasLocation = brewery.Location is not null,
                        brewery.Location?.BreweryPostLocationId,
                        brewery.Location?.CityId,
                        brewery.Location?.AddressLine1,
                        brewery.Location?.AddressLine2,
                        brewery.Location?.PostalCode,
                        brewery.Location?.Coordinates?.Latitude,
                        brewery.Location?.Coordinates?.Longitude,
                        Srid = GeographySrid,
                    },
                    cancellationToken: cancellationToken
                ),
                MapBreweryRowWithRating,
                RatingSplitOn
            );

            return rows.Single();
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <inheritdoc />
    public async Task<BreweryPostOwnership?> GetOwnershipAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<BreweryPostOwnership>(
            new CommandDefinition(
                """
                SELECT PostedByID AS PostedById, RowVersion
                FROM Brewery.BreweryPost
                WHERE BreweryPostID = @BreweryPostId;
                """,
                new { BreweryPostId = id },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task DeleteAsync(
        Guid id,
        byte[] rowVersion,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The rating, comment and like foreign keys have no ON DELETE CASCADE, so those rows
            // go first, and the checks run before them. XLOCK on the brewery row blocks a new
            // child row until COMMIT. The location and photo links cascade.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    IF NOT EXISTS (
                        SELECT 1 FROM Brewery.BreweryPost WITH (XLOCK, HOLDLOCK)
                        WHERE BreweryPostID = @BreweryPostId AND RowVersion = @RowVersion
                    )
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1 FROM Brewery.BreweryPost WHERE BreweryPostID = @BreweryPostId
                        )
                            THROW 50404, 'Brewery not found.', 1;
                        THROW 50409, 'Brewery was modified by another request. Reload and try again.', 1;
                    END;

                    IF EXISTS (
                        SELECT 1 FROM Beer.BeerPost WITH (UPDLOCK, HOLDLOCK)
                        WHERE BrewedByID = @BreweryPostId
                    )
                        THROW 50409, 'Delete the beers of this brewery first.', 1;

                    DELETE FROM Brewery.BreweryPostRating WHERE BreweryPostID = @BreweryPostId;
                    DELETE FROM Brewery.BreweryPostComment WHERE BreweryPostID = @BreweryPostId;
                    DELETE FROM Brewery.BreweryPostLike WHERE BreweryPostID = @BreweryPostId;
                    DELETE FROM Brewery.BreweryPost WHERE BreweryPostID = @BreweryPostId;

                    COMMIT;
                    """,
                    new { BreweryPostId = id, RowVersion = rowVersion },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <inheritdoc />
    public async Task CreateAsync(
        BreweryPost brewery,
        CancellationToken cancellationToken = default
    )
    {
        if (brewery.Location is null)
            throw new ArgumentException("Location must be provided when creating a brewery.");

        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The foreign keys check the user and the city in the same statements as the INSERTs,
            // so no lock is needed. After an error the transaction can only roll back, so the
            // CATCH does that before it reads. Error 547 also covers CHECK constraints, so the
            // CATCH re-raises it when every referenced row exists.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;

                    BEGIN TRY
                        BEGIN TRAN;

                        INSERT INTO Brewery.BreweryPost
                            (BreweryPostID, BreweryName, Description, PostedByID)
                        VALUES
                            (@BreweryPostId, @BreweryName, @Description, @PostedById);

                        INSERT INTO Brewery.BreweryPostLocation
                            (BreweryPostLocationID,
                             BreweryPostID,
                             CityID,
                             AddressLine1,
                             AddressLine2,
                             PostalCode,
                             Coordinates)
                        VALUES (@BreweryPostLocationId,
                                @BreweryPostId,
                                @CityId,
                                @AddressLine1,
                                @AddressLine2,
                                @PostalCode,
                                CASE
                                    WHEN @Latitude IS NULL THEN NULL
                                    ELSE geography::Point(@Latitude, @Longitude, @Srid)
                                END);

                        COMMIT;
                    END TRY
                    BEGIN CATCH
                        IF XACT_STATE() <> 0
                            ROLLBACK;
                        IF ERROR_NUMBER() = 547
                        BEGIN
                            IF NOT EXISTS (
                                SELECT 1 FROM Auth.UserAccount WHERE UserAccountID = @PostedById
                            )
                                THROW 50404, 'User not found.', 1;
                            IF NOT EXISTS (SELECT 1 FROM Geolocation.City WHERE CityID = @CityId)
                                THROW 50404, 'City not found.', 1;
                        END;
                        THROW;
                    END CATCH;
                    """,
                    new
                    {
                        brewery.BreweryPostId,
                        brewery.BreweryName,
                        brewery.Description,
                        brewery.PostedById,
                        brewery.Location.BreweryPostLocationId,
                        brewery.Location.CityId,
                        brewery.Location.AddressLine1,
                        brewery.Location.AddressLine2,
                        brewery.Location.PostalCode,
                        brewery.Location.Coordinates?.Latitude,
                        brewery.Location.Coordinates?.Longitude,
                        Srid = GeographySrid,
                    },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <summary>
    ///     Reconstructs a brewery post and its optional location hierarchy from a joined row.
    /// </summary>
    private static BreweryPost MapBreweryRow(
        BreweryPost post,
        BreweryPostLocation? location,
        City? city,
        StateProvince? stateProvince,
        Country? country
    )
    {
        if (location is null)
            return post;

        // The schema guarantees that whenever a location row was joined in, its City/StateProvince/
        // Country chain was too, so these are never null alongside a non-null location.
        city!.StateProvinceId = stateProvince!.StateProvinceId;
        stateProvince.CountryId = country!.CountryId;
        stateProvince.Country = country;
        city.StateProvince = stateProvince;

        location.BreweryPostId = post.BreweryPostId;
        location.CityId = city.CityId;
        location.City = city;

        post.Location = location;
        return post;
    }

    /// <summary>
    ///     Reconstructs a brewery row and attaches its database-calculated average rating.
    /// </summary>
    private static BreweryPost MapBreweryRowWithRating(
        BreweryPost post,
        BreweryPostLocation? location,
        City? city,
        StateProvince? stateProvince,
        Country? country,
        RatingRow? rating
    )
    {
        BreweryPost mapped = MapBreweryRow(post, location, city, stateProvince, country);
        mapped.AverageRating = rating?.AverageRating;
        mapped.RatingCount = rating?.RatingCount ?? 0;
        mapped.YourRating = rating?.YourRating;
        return mapped;
    }

    /// <summary>
    ///     Reconstructs a brewery row and attaches its database-calculated distance.
    /// </summary>
    private static BreweryPost MapBreweryRowWithDistance(
        BreweryPost post,
        BreweryPostLocation location,
        City city,
        StateProvince stateProvince,
        Country country,
        DistanceRow distance,
        CoordinateData origin
    )
    {
        BreweryPost mapped = MapBreweryRow(post, location, city, stateProvince, country);
        mapped.DistanceFromUser = new DistanceInformation(origin, distance.DistanceMetres);
        return mapped;
    }

    /// <summary>
    ///     Holds the distance calculated by a proximity query.
    /// </summary>
    private sealed class DistanceRow
    {
        public double DistanceMetres { get; set; }
    }

    /// <summary>
    ///     Holds the rating aggregates calculated by the rating view.
    /// </summary>
    private sealed class RatingRow
    {
        public double? AverageRating { get; set; }
        public int RatingCount { get; set; }
        public int? YourRating { get; set; }
    }
}
