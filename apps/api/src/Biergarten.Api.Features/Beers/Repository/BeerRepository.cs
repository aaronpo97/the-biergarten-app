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
                    bp.RowVersion
                FROM Beer.BeerPost bp
                INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = bp.PostedByID
                INNER JOIN Brewery.BreweryPost br ON br.BreweryPostID = bp.BrewedByID
                INNER JOIN Beer.BeerStyle bs ON bs.BeerStyleID = bp.BeerStyleID
                LEFT JOIN Brewery.BreweryPostLocation bpl ON bpl.BreweryPostID = br.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON cd.CityID = bpl.CityID
                WHERE bp.BeerPostID = @BeerPostId
                """,
                new { BeerPostId = id },
                cancellationToken: cancellationToken
            )
        );

        return row?.ToEntity();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BeerPost>> GetAllAsync(
        int limit,
        int offset,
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
                    bp.RowVersion
                FROM Beer.BeerPost bp
                INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = bp.PostedByID
                INNER JOIN Brewery.BreweryPost br ON br.BreweryPostID = bp.BrewedByID
                INNER JOIN Beer.BeerStyle bs ON bs.BeerStyleID = bp.BeerStyleID
                LEFT JOIN Brewery.BreweryPostLocation bpl ON bpl.BreweryPostID = br.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON cd.CityID = bpl.CityID
                ORDER BY bp.CreatedAt DESC, bp.BeerPostID DESC
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY
                """,
                new { Offset = offset, Limit = limit },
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
                    bp.RowVersion
                FROM Beer.BeerPost bp
                INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = bp.PostedByID
                INNER JOIN Brewery.BreweryPost br ON br.BreweryPostID = bp.BrewedByID
                INNER JOIN Beer.BeerStyle bs ON bs.BeerStyleID = bp.BeerStyleID
                LEFT JOIN Brewery.BreweryPostLocation bpl ON bpl.BreweryPostID = br.BreweryPostID
                LEFT JOIN Geolocation.CityDetail cd ON cd.CityID = bpl.CityID
                WHERE bp.BrewedByID = @BreweryPostId
                ORDER BY bp.CreatedAt DESC, bp.BeerPostID DESC
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY;
                """,
                new
                {
                    BreweryPostId = breweryPostId,
                    Offset = offset,
                    Limit = limit,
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
        await using DbTransaction transaction = await connection.BeginTransactionAsync(
            cancellationToken
        );

        try
        {
            // REPEATABLEREAD holds the shared locks until commit. Without it, a concurrent delete
            // between this check and the INSERT raises FK error 547, which surfaces as a 503.
            ReferenceRow references = await connection.QuerySingleAsync<ReferenceRow>(
                new CommandDefinition(
                    """
                    SELECT
                        CAST(CASE WHEN EXISTS (
                            SELECT 1 FROM Auth.UserAccount WITH (REPEATABLEREAD)
                            WHERE UserAccountID = @PostedById
                        ) THEN 1 ELSE 0 END AS BIT) AS UserExists,
                        CAST(CASE WHEN EXISTS (
                            SELECT 1 FROM Brewery.BreweryPost WITH (REPEATABLEREAD)
                            WHERE BreweryPostID = @BrewedById
                        ) THEN 1 ELSE 0 END AS BIT) AS BreweryExists,
                        CAST(CASE WHEN EXISTS (
                            SELECT 1 FROM Beer.BeerStyle WITH (REPEATABLEREAD)
                            WHERE BeerStyleID = @BeerStyleId
                        ) THEN 1 ELSE 0 END AS BIT) AS StyleExists
                    """,
                    new
                    {
                        beer.PostedById,
                        beer.BrewedById,
                        beer.BeerStyleId,
                    },
                    transaction,
                    cancellationToken: cancellationToken
                )
            );

            if (!references.UserExists)
                throw new NotFoundException($"User with ID {beer.PostedById} not found.");
            if (!references.BreweryExists)
                throw new NotFoundException($"Brewery with ID {beer.BrewedById} not found.");
            if (!references.StyleExists)
                throw new NotFoundException($"Beer style with ID {beer.BeerStyleId} not found.");

            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    INSERT INTO Beer.BeerPost
                        (BeerPostID, Name, Description, ABV, IBU, PostedByID, BeerStyleID,
                         BrewedByID)
                    VALUES
                        (@BeerPostId, @Name, @Description, @Abv, @Ibu, @PostedById, @BeerStyleId,
                         @BrewedById)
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
                    transaction,
                    cancellationToken: cancellationToken
                )
            );

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackQuietlyAsync(transaction);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<BeerPost> UpdateAsync(
        BeerPost beer,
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
                        bp.RowVersion
                    FROM Beer.BeerPost bp
                    INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = bp.PostedByID
                    INNER JOIN Brewery.BreweryPost br ON br.BreweryPostID = bp.BrewedByID
                    INNER JOIN Beer.BeerStyle bs ON bs.BeerStyleID = bp.BeerStyleID
                    LEFT JOIN Brewery.BreweryPostLocation bpl ON bpl.BreweryPostID = br.BreweryPostID
                    LEFT JOIN Geolocation.CityDetail cd ON cd.CityID = bpl.CityID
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
    ///     Holds the existence check of the rows that a new beer post references.
    /// </summary>
    private sealed class ReferenceRow
    {
        public bool UserExists { get; set; }
        public bool BreweryExists { get; set; }
        public bool StyleExists { get; set; }
    }

    /// <summary>
    ///     Holds one beer post row with its poster, brewery, brewery place and style.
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
            };
    }
}
