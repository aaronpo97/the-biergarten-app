using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Implements beer persistence with Dapper.
/// </summary>
public class BeerRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IBeerRepository
{
    // Each statement is one complete SQL literal, with no shared fragments. Every brewery has at
    // most one location, so the location joins add no rows.

    /// <inheritdoc />
    public async Task<BeerPost?> GetByIdAsync(
        Guid id,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        BeerRow? row = await connection.QuerySingleOrDefaultAsync<BeerRow>(
            new CommandDefinition(
                """
                SELECT
                    bp.BeerPostID AS BeerPostId,
                    bp.Name,
                    bp.Description,
                    bp.ABV AS Abv,
                    bp.IBU AS Ibu,
                    bp.PostedByID AS PostedById,
                    ua.Username AS PostedByUsername,
                    bp.BrewedByID AS BrewedById,
                    br.BreweryName,
                    cd.CityName,
                    cd.StateProvinceName,
                    cd.CountryName,
                    bp.BeerStyleID AS BeerStyleId,
                    bs.StyleName,
                    bp.CreatedAt,
                    bp.UpdatedAt,
                    bp.RowVersion,
                    ar.AverageRating,
                    ISNULL(ar.RatingCount, 0) AS RatingCount,
                    yr.Rating AS YourRating,
                    ISNULL(lc.LikeCount, 0) AS LikeCount,
                    CASE
                        WHEN @RequestingUserId IS NULL THEN NULL
                        ELSE CAST(CASE WHEN yl.BeerPostLikeID IS NULL THEN 0 ELSE 1 END AS BIT)
                    END AS YouLiked
                FROM Beer.BeerPost bp
                INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = bp.PostedByID
                INNER JOIN Brewery.BreweryPost br ON br.BreweryPostID = bp.BrewedByID
                INNER JOIN Beer.BeerStyle bs ON bs.BeerStyleID = bp.BeerStyleID
                LEFT JOIN Brewery.BreweryPostLocation bpl ON bpl.BreweryPostID = br.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON cd.CityID = bpl.CityID
                LEFT JOIN Beer.BeerPostAverageRating ar ON ar.BeerPostID = bp.BeerPostID
                LEFT JOIN Beer.BeerPostLikeCount lc ON lc.BeerPostID = bp.BeerPostID
                LEFT JOIN Beer.BeerPostActiveRating yr
                    ON yr.BeerPostID = bp.BeerPostID
                    AND yr.RatedByID = @RequestingUserId
                LEFT JOIN Beer.BeerPostLike yl
                    ON yl.BeerPostID = bp.BeerPostID
                    AND yl.LikedByID = @RequestingUserId
                    AND yl.ValidTo IS NULL
                WHERE bp.BeerPostID = @BeerPostId
                """,
                new { BeerPostId = id, RequestingUserId = requestingUserId },
                cancellationToken: cancellationToken
            )
        );

        return row?.ToEntity();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BeerPost>> GetAllAsync(
        int limit,
        int offset,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        // BeerPostID breaks ties between posts with the same CreatedAt (for example, posts from
        // one seed load), so that the pages do not overlap.
        IEnumerable<BeerRow> rows = await connection.QueryAsync<BeerRow>(
            new CommandDefinition(
                """
                SELECT
                    bp.BeerPostID AS BeerPostId,
                    bp.Name,
                    bp.Description,
                    bp.ABV AS Abv,
                    bp.IBU AS Ibu,
                    bp.PostedByID AS PostedById,
                    ua.Username AS PostedByUsername,
                    bp.BrewedByID AS BrewedById,
                    br.BreweryName,
                    cd.CityName,
                    cd.StateProvinceName,
                    cd.CountryName,
                    bp.BeerStyleID AS BeerStyleId,
                    bs.StyleName,
                    bp.CreatedAt,
                    bp.UpdatedAt,
                    bp.RowVersion,
                    ar.AverageRating,
                    ISNULL(ar.RatingCount, 0) AS RatingCount,
                    yr.Rating AS YourRating,
                    ISNULL(lc.LikeCount, 0) AS LikeCount,
                    CASE
                        WHEN @RequestingUserId IS NULL THEN NULL
                        ELSE CAST(CASE WHEN yl.BeerPostLikeID IS NULL THEN 0 ELSE 1 END AS BIT)
                    END AS YouLiked
                FROM Beer.BeerPost bp
                INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = bp.PostedByID
                INNER JOIN Brewery.BreweryPost br ON br.BreweryPostID = bp.BrewedByID
                INNER JOIN Beer.BeerStyle bs ON bs.BeerStyleID = bp.BeerStyleID
                LEFT JOIN Brewery.BreweryPostLocation bpl ON bpl.BreweryPostID = br.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON cd.CityID = bpl.CityID
                LEFT JOIN Beer.BeerPostAverageRating ar ON ar.BeerPostID = bp.BeerPostID
                LEFT JOIN Beer.BeerPostLikeCount lc ON lc.BeerPostID = bp.BeerPostID
                LEFT JOIN Beer.BeerPostActiveRating yr
                    ON yr.BeerPostID = bp.BeerPostID
                    AND yr.RatedByID = @RequestingUserId
                LEFT JOIN Beer.BeerPostLike yl
                    ON yl.BeerPostID = bp.BeerPostID
                    AND yl.LikedByID = @RequestingUserId
                    AND yl.ValidTo IS NULL
                ORDER BY bp.CreatedAt DESC, bp.BeerPostID DESC
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY
                """,
                new
                {
                    Offset = offset,
                    Limit = limit,
                    RequestingUserId = requestingUserId,
                },
                cancellationToken: cancellationToken
            )
        );

        return rows.Select(row => row.ToEntity());
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BeerPost>> GetByBreweryAsync(
        Guid breweryPostId,
        int limit,
        int offset,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        // One batch, one round trip: the existence check tells an unknown brewery (404) from a
        // brewery with no beers (empty list). The ORDER BY matches GetAllAsync.
        await using SqlMapper.GridReader results = await connection.QueryMultipleAsync(
            new CommandDefinition(
                """
                SELECT CAST(CASE WHEN EXISTS (
                    SELECT 1 FROM Brewery.BreweryPost WHERE BreweryPostID = @BreweryPostId
                ) THEN 1 ELSE 0 END AS BIT);

                SELECT
                    bp.BeerPostID AS BeerPostId,
                    bp.Name,
                    bp.Description,
                    bp.ABV AS Abv,
                    bp.IBU AS Ibu,
                    bp.PostedByID AS PostedById,
                    ua.Username AS PostedByUsername,
                    bp.BrewedByID AS BrewedById,
                    br.BreweryName,
                    cd.CityName,
                    cd.StateProvinceName,
                    cd.CountryName,
                    bp.BeerStyleID AS BeerStyleId,
                    bs.StyleName,
                    bp.CreatedAt,
                    bp.UpdatedAt,
                    bp.RowVersion,
                    ar.AverageRating,
                    ISNULL(ar.RatingCount, 0) AS RatingCount,
                    yr.Rating AS YourRating,
                    ISNULL(lc.LikeCount, 0) AS LikeCount,
                    CASE
                        WHEN @RequestingUserId IS NULL THEN NULL
                        ELSE CAST(CASE WHEN yl.BeerPostLikeID IS NULL THEN 0 ELSE 1 END AS BIT)
                    END AS YouLiked
                FROM Beer.BeerPost bp
                INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = bp.PostedByID
                INNER JOIN Brewery.BreweryPost br ON br.BreweryPostID = bp.BrewedByID
                INNER JOIN Beer.BeerStyle bs ON bs.BeerStyleID = bp.BeerStyleID
                LEFT JOIN Brewery.BreweryPostLocation bpl ON bpl.BreweryPostID = br.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON cd.CityID = bpl.CityID
                LEFT JOIN Beer.BeerPostAverageRating ar ON ar.BeerPostID = bp.BeerPostID
                LEFT JOIN Beer.BeerPostLikeCount lc ON lc.BeerPostID = bp.BeerPostID
                LEFT JOIN Beer.BeerPostActiveRating yr
                    ON yr.BeerPostID = bp.BeerPostID
                    AND yr.RatedByID = @RequestingUserId
                LEFT JOIN Beer.BeerPostLike yl
                    ON yl.BeerPostID = bp.BeerPostID
                    AND yl.LikedByID = @RequestingUserId
                    AND yl.ValidTo IS NULL
                WHERE bp.BrewedByID = @BreweryPostId
                ORDER BY bp.CreatedAt DESC, bp.BeerPostID DESC
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY;
                """,
                new
                {
                    BreweryPostId = breweryPostId,
                    Offset = offset,
                    Limit = limit,
                    RequestingUserId = requestingUserId,
                },
                cancellationToken: cancellationToken
            )
        );

        if (!await results.ReadSingleAsync<bool>())
            throw new NotFoundException($"Brewery with ID {breweryPostId} not found.");

        IEnumerable<BeerRow> rows = await results.ReadAsync<BeerRow>();
        return rows.Select(row => row.ToEntity()).ToList();
    }

    /// <inheritdoc />
    public async Task CreateAsync(BeerPost beer, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The foreign keys check the user, brewery and style in the same statement as the
            // INSERT, so no lock is needed. Error 547 also covers CHECK constraints, so the
            // CATCH re-raises it when every referenced row exists.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;

                    BEGIN TRY
                        INSERT INTO Beer.BeerPost
                            (BeerPostID, Name, Description, ABV, IBU, PostedByID, BeerStyleID,
                             BrewedByID)
                        VALUES
                            (@BeerPostId, @Name, @Description, @Abv, @Ibu, @PostedById,
                             @BeerStyleId, @BrewedById);
                    END TRY
                    BEGIN CATCH
                        IF ERROR_NUMBER() = 547
                        BEGIN
                            IF NOT EXISTS (
                                SELECT 1 FROM Auth.UserAccount WHERE UserAccountID = @PostedById
                            )
                                THROW 50404, 'User not found.', 1;
                            IF NOT EXISTS (
                                SELECT 1 FROM Brewery.BreweryPost WHERE BreweryPostID = @BrewedById
                            )
                                THROW 50404, 'Brewery not found.', 1;
                            IF NOT EXISTS (
                                SELECT 1 FROM Beer.BeerStyle WHERE BeerStyleID = @BeerStyleId
                            )
                                THROW 50404, 'Beer style not found.', 1;
                        END;
                        THROW;
                    END CATCH;
                    """,
                    new
                    {
                        beer.BeerPostId,
                        beer.Name,
                        beer.Description,
                        beer.Abv,
                        beer.Ibu,
                        beer.PostedById,
                        beer.BeerStyleId,
                        beer.BrewedById,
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

    /// <inheritdoc />
    public async Task<BeerPost> UpdateAsync(
        BeerPost beer,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            BeerRow row = await connection.QuerySingleAsync<BeerRow>(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    UPDATE Beer.BeerPost
                    SET Name = @Name,
                        Description = @Description,
                        ABV = @Abv,
                        IBU = @Ibu,
                        BeerStyleID = @BeerStyleId,
                        UpdatedAt = SYSUTCDATETIME()
                    WHERE BeerPostID = @BeerPostId
                      AND RowVersion = @RowVersion
                      AND EXISTS (SELECT 1 FROM Beer.BeerStyle WHERE BeerStyleID = @BeerStyleId);

                    IF @@ROWCOUNT = 0
                    BEGIN
                        IF NOT EXISTS (SELECT 1 FROM Beer.BeerPost WHERE BeerPostID = @BeerPostId)
                            THROW 50404, 'Beer not found.', 1;
                        IF NOT EXISTS (SELECT 1 FROM Beer.BeerStyle WHERE BeerStyleID = @BeerStyleId)
                            THROW 50404, 'Beer style not found.', 1;
                        THROW 50409, 'Beer was modified by another request. Reload and try again.', 1;
                    END;

                    COMMIT;

                    SELECT
                        bp.BeerPostID AS BeerPostId,
                        bp.Name,
                        bp.Description,
                        bp.ABV AS Abv,
                        bp.IBU AS Ibu,
                        bp.PostedByID AS PostedById,
                        ua.Username AS PostedByUsername,
                        bp.BrewedByID AS BrewedById,
                        br.BreweryName,
                        cd.CityName,
                        cd.StateProvinceName,
                        cd.CountryName,
                        bp.BeerStyleID AS BeerStyleId,
                        bs.StyleName,
                        bp.CreatedAt,
                        bp.UpdatedAt,
                        bp.RowVersion,
                        ar.AverageRating,
                        ISNULL(ar.RatingCount, 0) AS RatingCount,
                        yr.Rating AS YourRating,
                        ISNULL(lc.LikeCount, 0) AS LikeCount,
                        CASE
                            WHEN @RequestingUserId IS NULL THEN NULL
                            ELSE CAST(CASE WHEN yl.BeerPostLikeID IS NULL THEN 0 ELSE 1 END AS BIT)
                        END AS YouLiked
                    FROM Beer.BeerPost bp
                    INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = bp.PostedByID
                    INNER JOIN Brewery.BreweryPost br ON br.BreweryPostID = bp.BrewedByID
                    INNER JOIN Beer.BeerStyle bs ON bs.BeerStyleID = bp.BeerStyleID
                    LEFT JOIN Brewery.BreweryPostLocation bpl ON bpl.BreweryPostID = br.BreweryPostID
                    LEFT JOIN Geolocation.CityDetail cd ON cd.CityID = bpl.CityID
                    LEFT JOIN Beer.BeerPostAverageRating ar ON ar.BeerPostID = bp.BeerPostID
                    LEFT JOIN Beer.BeerPostLikeCount lc ON lc.BeerPostID = bp.BeerPostID
                    LEFT JOIN Beer.BeerPostActiveRating yr
                        ON yr.BeerPostID = bp.BeerPostID
                        AND yr.RatedByID = @RequestingUserId
                    LEFT JOIN Beer.BeerPostLike yl
                        ON yl.BeerPostID = bp.BeerPostID
                        AND yl.LikedByID = @RequestingUserId
                        AND yl.ValidTo IS NULL
                    WHERE bp.BeerPostID = @BeerPostId;
                    """,
                    new
                    {
                        beer.BeerPostId,
                        beer.Name,
                        beer.Description,
                        beer.Abv,
                        beer.Ibu,
                        beer.BeerStyleId,
                        beer.RowVersion,
                        RequestingUserId = requestingUserId,
                    },
                    cancellationToken: cancellationToken
                )
            );

            return row.ToEntity();
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <inheritdoc />
    public async Task<BeerPostOwnership?> GetOwnershipAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<BeerPostOwnership>(
            new CommandDefinition(
                """
                SELECT PostedByID AS PostedById, RowVersion
                FROM Beer.BeerPost
                WHERE BeerPostID = @BeerPostId;
                """,
                new { BeerPostId = id },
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
            // Comments and photo links go with the post through ON DELETE CASCADE.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    DELETE FROM Beer.BeerPost
                    WHERE BeerPostID = @BeerPostId
                      AND RowVersion = @RowVersion;

                    IF @@ROWCOUNT = 0
                    BEGIN
                        IF NOT EXISTS (SELECT 1 FROM Beer.BeerPost WHERE BeerPostID = @BeerPostId)
                            THROW 50404, 'Beer not found.', 1;
                        THROW 50409, 'Beer was modified by another request. Reload and try again.', 1;
                    END;
                    """,
                    new { BeerPostId = id, RowVersion = rowVersion },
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
    ///     Holds one beer post row with its poster, brewery, brewery place, style, aggregates and the
    ///     requesting user's rating and like.
    /// </summary>
    private sealed class BeerRow
    {
        public Guid BeerPostId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Abv { get; set; }
        public int Ibu { get; set; }
        public Guid PostedById { get; set; }
        public string PostedByUsername { get; set; } = string.Empty;
        public Guid BrewedById { get; set; }
        public string BreweryName { get; set; } = string.Empty;
        public string? CityName { get; set; }
        public string? StateProvinceName { get; set; }
        public string? CountryName { get; set; }
        public Guid BeerStyleId { get; set; }
        public string StyleName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[]? RowVersion { get; set; }
        public double? AverageRating { get; set; }
        public int RatingCount { get; set; }
        public int? YourRating { get; set; }
        public int LikeCount { get; set; }
        public bool? YouLiked { get; set; }

        public BeerPost ToEntity() =>
            new()
            {
                BeerPostId = BeerPostId,
                Name = Name,
                Description = Description,
                Abv = Abv,
                Ibu = Ibu,
                PostedById = PostedById,
                PostedBy = new UserAccount
                {
                    UserAccountId = PostedById,
                    Username = PostedByUsername,
                },
                BrewedById = BrewedById,
                BrewedBy = new BreweryPost
                {
                    BreweryPostId = BrewedById,
                    BreweryName = BreweryName,
                    Location = CityName is null
                        ? null
                        : new BreweryPostLocation
                        {
                            BreweryPostId = BrewedById,
                            City = new City
                            {
                                CityName = CityName,
                                StateProvince = new StateProvince
                                {
                                    StateProvinceName = StateProvinceName ?? string.Empty,
                                    Country = new Country
                                    {
                                        CountryName = CountryName ?? string.Empty,
                                    },
                                },
                            },
                        },
                },
                BeerStyleId = BeerStyleId,
                BeerStyle = new BeerStyle { BeerStyleId = BeerStyleId, BeerStyleName = StyleName },
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt,
                RowVersion = RowVersion,
                AverageRating = AverageRating,
                RatingCount = RatingCount,
                YourRating = YourRating,
                LikeCount = LikeCount,
                YouLiked = YouLiked,
            };
    }
}
