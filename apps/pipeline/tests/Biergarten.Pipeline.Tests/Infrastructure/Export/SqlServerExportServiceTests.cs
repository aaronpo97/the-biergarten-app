using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Export;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.Abstractions;

namespace Biergarten.Pipeline.Tests.Infrastructure.Export;

public class SqlServerExportServiceTests(PipelineDatabaseFixture fixture)
    : IClassFixture<PipelineDatabaseFixture>
{
    private static readonly City Montreal = new(
        "Montréal",
        "Quebec",
        "CA-QC",
        "Canada",
        "CA",
        -73.5673,
        45.5017,
        ["fr", "en"],
        new PostalCodeSpec(
            @"^[A-Z]\d[A-Z] ?\d[A-Z]\d$",
            ["^H\\d[A-Z]"],
            ["H2X 1Y4"],
            "radius, r=25km (prefix of 3)",
            [TestSources.GeoNames]
        ),
        [TestSources.Article()],
        [TestSources.GeoNames]
    );

    private static readonly City Brussels = new(
        "Brussels",
        "Brussels-Capital",
        "BE-BRU",
        "Belgium",
        "BE",
        4.3517,
        50.8503,
        ["nl", "fr"],
        new PostalCodeSpec(
            @"^\d{4}$",
            ["^1\\d{3}$"],
            ["1000"],
            "radius, r=25km (full)",
            [TestSources.GeoNames]
        ),
        [TestSources.Article("Brussels")],
        [TestSources.GeoNames]
    );

    private SqlServerExportService CreateService(bool truncate = true) =>
        new(fixture.CreateFactory(), NullLogger<SqlServerExportService>.Instance, truncate);

    private static BreweryRecord BreweryIn(
        City city,
        string name,
        Guid ownerId,
        GenerationMetadata metadata
    ) =>
        new(
            new BreweryAddress(city, city.Longitude, city.Latitude, "12 Rue Saint-Paul", "H2Y 1G6"),
            new GeneratedBrewery(
                name,
                "An English description.",
                $"{name} Local",
                "Une description."
            ),
            ownerId,
            metadata
        );

    private static UserRecord UserIn(City city, string username, GenerationMetadata metadata) =>
        new(
            city,
            new SampledName("Marie", "Tremblay", "F"),
            new GeneratedUser(username, "I drink saisons.", 0.62),
            $"{username}@example.test",
            new DateOnly(1991, 4, 17),
            metadata,
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"avatars/{username}",
            "$argon2id$v=19$m=65536,t=4,p=2$c2FsdA$aGFzaA"
        );

    private static async Task<GenerationMetadata> BeginBatchAsync(
        SqlServerExportService service,
        string entityType,
        CancellationToken cancellationToken
    )
    {
        Guid batchId = await service.BeginGenerationBatchAsync(
            entityType,
            "mock",
            "v1",
            1,
            cancellationToken
        );
        return new GenerationMetadata(batchId, "mock", "v1");
    }

    private static async Task<Guid> SeedOwnerAsync(SqlServerExportService service)
    {
        GenerationMetadata metadata = await BeginBatchAsync(
            service,
            "User",
            TestContext.Current.CancellationToken
        );
        UserRecord owner = UserIn(Montreal, "brewery_owner", metadata);
        await service.ProcessUserAsync(owner, TestContext.Current.CancellationToken);
        return owner.UserAccountId;
    }

    [Fact]
    public async Task ProcessBreweryAsync_WritesBreweryAddressCityAndOwner()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        Guid ownerId = await SeedOwnerAsync(service);
        GenerationMetadata metadata = await BeginBatchAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );

        int breweryId = await service.ProcessBreweryAsync(
            BreweryIn(Montreal, "Harbourwall Brewing", ownerId, metadata),
            TestContext.Current.CancellationToken
        );

        breweryId.Should().BePositive();

        await using SqlConnection connection = new(fixture.ConnectionString);
        var row = await connection.QuerySingleAsync<(
            string NameEn,
            string AddressLine1,
            string CityName,
            Guid PostedByUserAccountId
        )>(
            """
            SELECT b.[NameEn], b.[AddressLine1], c.[CityName], b.[PostedByUserAccountID]
            FROM [Generated].[Brewery] b
            JOIN [Reference].[City] c ON c.[CityID] = b.[CityID]
            WHERE b.[BreweryID] = @breweryId;
            """,
            new { breweryId }
        );

        row.NameEn.Should().Be("Harbourwall Brewing");
        row.AddressLine1.Should().Be("12 Rue Saint-Paul");
        row.CityName.Should().Be("Montréal");
        row.PostedByUserAccountId.Should().Be(ownerId);
    }

    [Fact]
    public async Task ProcessBreweryAsync_GivesEachBreweryItsOwnBreweryPostId()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(cancellationToken);
        Guid ownerId = await SeedOwnerAsync(service);
        foreach (string name in (string[])["First", "Second"])
        {
            GenerationMetadata metadata = await BeginBatchAsync(
                service,
                "Brewery",
                cancellationToken
            );
            await service.ProcessBreweryAsync(
                BreweryIn(Montreal, name, ownerId, metadata),
                cancellationToken
            );
        }

        await using SqlConnection connection = new(fixture.ConnectionString);
        Guid[] ids =
        [
            .. await connection.QueryAsync<Guid>(
                "SELECT [BreweryPostID] FROM [Generated].[Brewery];"
            ),
        ];

        ids.Should().HaveCount(2).And.OnlyHaveUniqueItems().And.NotContain(Guid.Empty);
    }

    [Fact]
    public async Task ProcessBreweryAsync_WithUnknownOwner_ThrowsAndWritesNothing()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        GenerationMetadata metadata = await BeginBatchAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );

        SqlException exception = await Assert.ThrowsAsync<SqlException>(() =>
            service.ProcessBreweryAsync(
                BreweryIn(Montreal, "Ownerless", Guid.NewGuid(), metadata),
                TestContext.Current.CancellationToken
            )
        );

        exception.Message.Should().Contain("FK_GeneratedBrewery_PostedByUser");
        await using SqlConnection connection = new(fixture.ConnectionString);
        int breweryCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Generated].[Brewery];"
        );
        breweryCount.Should().Be(0);
    }

    [Fact]
    public async Task ProcessAsync_SharesOneCityRowAcrossRecords()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        Guid ownerId = await SeedOwnerAsync(service);
        GenerationMetadata breweryMetadata = await BeginBatchAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );
        GenerationMetadata userMetadata = await BeginBatchAsync(
            service,
            "User",
            TestContext.Current.CancellationToken
        );

        await service.ProcessBreweryAsync(
            BreweryIn(Montreal, "First", ownerId, breweryMetadata),
            TestContext.Current.CancellationToken
        );
        await service.ProcessBreweryAsync(
            BreweryIn(Montreal, "Second", ownerId, breweryMetadata),
            TestContext.Current.CancellationToken
        );
        await service.ProcessUserAsync(
            UserIn(Montreal, "marie", userMetadata),
            TestContext.Current.CancellationToken
        );
        await service.ProcessBreweryAsync(
            BreweryIn(Brussels, "Third", ownerId, breweryMetadata),
            TestContext.Current.CancellationToken
        );

        await using SqlConnection connection = new(fixture.ConnectionString);

        int cityCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Reference].[City];"
        );
        int breweryCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Generated].[Brewery];"
        );

        cityCount.Should().Be(2);
        breweryCount.Should().Be(3);
    }

    [Fact]
    public async Task ProcessUserAsync_RoundTripsProfileAndDerivedFields()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        GenerationMetadata metadata = await BeginBatchAsync(
            service,
            "User",
            TestContext.Current.CancellationToken
        );

        int userId = await service.ProcessUserAsync(
            UserIn(Montreal, "marie_saison", metadata),
            TestContext.Current.CancellationToken
        );

        await using SqlConnection connection = new(fixture.ConnectionString);
        var row = await connection.QuerySingleAsync<(
            string FirstName,
            string Username,
            double ActivityWeight,
            string Email,
            DateTime DateOfBirth
        )>(
            """
            SELECT [FirstName], [Username], [ActivityWeight], [Email], [DateOfBirth]
            FROM [Generated].[User] WHERE [UserID] = @userId;
            """,
            new { userId }
        );

        row.FirstName.Should().Be("Marie");
        row.Username.Should().Be("marie_saison");
        row.ActivityWeight.Should().Be(0.62);
        row.Email.Should().Be("marie_saison@example.test");
        DateOnly.FromDateTime(row.DateOfBirth).Should().Be(new DateOnly(1991, 4, 17));
    }

    [Fact]
    public async Task InitializeAsync_WithTruncate_ClearsPreviousRunAndReseedsIdentity()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using (SqlServerExportService first = CreateService())
        {
            await first.InitializeAsync(TestContext.Current.CancellationToken);
            Guid ownerId = await SeedOwnerAsync(first);
            GenerationMetadata metadata = await BeginBatchAsync(
                first,
                "Brewery",
                TestContext.Current.CancellationToken
            );
            await first.ProcessBreweryAsync(
                BreweryIn(Montreal, "Stale", ownerId, metadata),
                TestContext.Current.CancellationToken
            );
        }

        await using SqlServerExportService second = CreateService();
        await second.InitializeAsync(TestContext.Current.CancellationToken);
        Guid secondOwnerId = await SeedOwnerAsync(second);
        GenerationMetadata secondMetadata = await BeginBatchAsync(
            second,
            "Brewery",
            TestContext.Current.CancellationToken
        );

        int breweryId = await second.ProcessBreweryAsync(
            BreweryIn(Montreal, "Fresh", secondOwnerId, secondMetadata),
            TestContext.Current.CancellationToken
        );

        breweryId.Should().Be(1);

        await using SqlConnection connection = new(fixture.ConnectionString);
        int breweryCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Generated].[Brewery];"
        );

        breweryCount.Should().Be(1);
    }

    [Fact]
    public async Task ProcessBreweryAsync_WithOversizedAddress_LeavesNoOrphanedBrewery()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        Guid ownerId = await SeedOwnerAsync(service);
        GenerationMetadata metadata = await BeginBatchAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );

        BreweryRecord bad = BreweryIn(Montreal, "Doomed", ownerId, metadata) with
        {
            Address = BreweryIn(Montreal, "Doomed", ownerId, metadata).Address with
            {
                AddressLine1 = new string('x', 201),
            },
        };

        await Assert.ThrowsAnyAsync<SqlException>(() =>
            service.ProcessBreweryAsync(bad, TestContext.Current.CancellationToken)
        );

        await using SqlConnection connection = new(fixture.ConnectionString);
        int breweryCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Generated].[Brewery];"
        );

        breweryCount.Should().Be(0);
    }

    [Fact]
    public async Task ProcessBreweryAsync_BeforeInitialize_Throws()
    {
        await using SqlServerExportService service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ProcessBreweryAsync(
                BreweryIn(
                    Montreal,
                    "Too early",
                    Guid.NewGuid(),
                    new GenerationMetadata(Guid.NewGuid(), "mock", "v1")
                ),
                TestContext.Current.CancellationToken
            )
        );
    }

    [Fact]
    public async Task ExportBeerStylesAsync_InsertsStylesAndIgnoresRepeatRuns()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        BeerStyle[] styles =
        [
            new("Gose", "A sour, salty wheat beer.", null, 4.2m, 4.8m, 5, 15),
            new("Sahti", "A Finnish farmhouse ale.", null, 7.0m, 8.5m, 0, 15),
        ];

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);

        await service.ExportBeerStylesAsync(styles, TestContext.Current.CancellationToken);
        await service.ExportBeerStylesAsync(styles, TestContext.Current.CancellationToken);

        await using SqlConnection connection = new(fixture.ConnectionString);
        int styleCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Reference].[BeerStyle] WHERE [StyleName] IN ('Gose', 'Sahti');"
        );

        styleCount.Should().Be(2);
    }

    private static readonly BeerStyle Gose = new(
        "Gose",
        "A sour, salty wheat beer.",
        null,
        4.2m,
        4.8m,
        5,
        15
    );

    private static BeerRecord BeerFor(
        int breweryId,
        BeerStyle style,
        string name,
        GenerationMetadata metadata
    ) =>
        new(
            breweryId,
            style,
            new GeneratedBeer(name, "A tart, salty wheat beer.", 4.5m, 8),
            metadata
        );

    // Exports the Gose style plus one brewery and returns the brewery id and a beer batch's metadata.
    private async Task<(int BreweryId, GenerationMetadata BeerMetadata)> SeedBreweryAsync(
        SqlServerExportService service
    )
    {
        await service.ExportBeerStylesAsync([Gose], TestContext.Current.CancellationToken);
        Guid ownerId = await SeedOwnerAsync(service);
        GenerationMetadata breweryMetadata = await BeginBatchAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );
        int breweryId = await service.ProcessBreweryAsync(
            BreweryIn(Montreal, "Harbourwall Brewing", ownerId, breweryMetadata),
            TestContext.Current.CancellationToken
        );
        GenerationMetadata beerMetadata = await BeginBatchAsync(
            service,
            "Beer",
            TestContext.Current.CancellationToken
        );
        return (breweryId, beerMetadata);
    }

    [Fact]
    public async Task ProcessBeerAsync_WritesBeerLinkedToBreweryAndStyle()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        (int breweryId, GenerationMetadata metadata) = await SeedBreweryAsync(service);

        int beerId = await service.ProcessBeerAsync(
            BeerFor(breweryId, Gose, "Salt Spray Gose", metadata),
            TestContext.Current.CancellationToken
        );

        beerId.Should().BePositive();

        await using SqlConnection connection = new(fixture.ConnectionString);
        var row = await connection.QuerySingleAsync<(
            string Name,
            decimal Abv,
            int Ibu,
            int BreweryId,
            string StyleName
        )>(
            """
            SELECT b.[Name], b.[Abv], b.[Ibu], b.[BreweryID] AS [BreweryId], s.[StyleName]
            FROM [Generated].[Beer] b
            JOIN [Reference].[BeerStyle] s ON s.[BeerStyleID] = b.[BeerStyleID]
            WHERE b.[BeerID] = @beerId;
            """,
            new { beerId }
        );

        row.Name.Should().Be("Salt Spray Gose");
        row.Abv.Should().Be(4.5m);
        row.Ibu.Should().Be(8);
        row.BreweryId.Should().Be(breweryId);
        row.StyleName.Should().Be("Gose");
    }

    [Fact]
    public async Task ProcessBeerAsync_WithUnknownStyle_ThrowsNamingTheStyle()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        (int breweryId, GenerationMetadata metadata) = await SeedBreweryAsync(service);
        BeerStyle unknown = new("No Such Style", "Not exported.", null, null, null, null, null);

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
                service.ProcessBeerAsync(
                    BeerFor(breweryId, unknown, "Orphan Ale", metadata),
                    TestContext.Current.CancellationToken
                )
        );

        exception.Message.Should().Contain("No Such Style").And.Contain("Orphan Ale");
    }

    [Fact]
    public async Task ProcessBeerAsync_WithUnknownBrewery_ThrowsAndWritesNothing()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        (_, GenerationMetadata metadata) = await SeedBreweryAsync(service);

        await Assert.ThrowsAsync<SqlException>(() =>
            service.ProcessBeerAsync(
                BeerFor(int.MaxValue, Gose, "Orphan Ale", metadata),
                TestContext.Current.CancellationToken
            )
        );

        await using SqlConnection connection = new(fixture.ConnectionString);
        int beerCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Generated].[Beer];"
        );
        beerCount.Should().Be(0);
    }

    [Fact]
    public async Task ProcessBeerAsync_WithOutOfRangeAbv_ThrowsAndWritesNothing()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        (int breweryId, GenerationMetadata metadata) = await SeedBreweryAsync(service);
        BeerRecord bad = BeerFor(breweryId, Gose, "Too Strong", metadata) with
        {
            Beer = new GeneratedBeer("Too Strong", "Over the ABV limit.", 68m, 8),
        };

        await Assert.ThrowsAsync<SqlException>(() =>
            service.ProcessBeerAsync(bad, TestContext.Current.CancellationToken)
        );

        await using SqlConnection connection = new(fixture.ConnectionString);
        int beerCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Generated].[Beer];"
        );
        beerCount.Should().Be(0);
    }

    [Fact]
    public async Task InitializeAsync_WithTruncate_ClearsBeersAndRestartsTheirIds()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using (SqlServerExportService first = CreateService())
        {
            await first.InitializeAsync(TestContext.Current.CancellationToken);
            (int firstBreweryId, GenerationMetadata firstMetadata) = await SeedBreweryAsync(first);
            await first.ProcessBeerAsync(
                BeerFor(firstBreweryId, Gose, "First Run Gose", firstMetadata),
                TestContext.Current.CancellationToken
            );
        }

        await using SqlServerExportService second = CreateService();
        await second.InitializeAsync(TestContext.Current.CancellationToken);
        (int breweryId, GenerationMetadata metadata) = await SeedBreweryAsync(second);
        int beerId = await second.ProcessBeerAsync(
            BeerFor(breweryId, Gose, "Second Run Gose", metadata),
            TestContext.Current.CancellationToken
        );

        beerId.Should().Be(1);
        await using SqlConnection connection = new(fixture.ConnectionString);
        int beerCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Generated].[Beer];"
        );
        beerCount.Should().Be(1);
    }

    [Fact]
    public async Task ProcessBeerAsync_BeforeInitialize_Throws()
    {
        await using SqlServerExportService service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ProcessBeerAsync(
                BeerFor(1, Gose, "Too early", new GenerationMetadata(Guid.NewGuid(), "mock", "v1")),
                TestContext.Current.CancellationToken
            )
        );
    }

    [Fact]
    public async Task BeginAndCompleteGenerationBatchAsync_RoundTripsCountsAndStatus()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);

        Guid batchId = await service.BeginGenerationBatchAsync(
            "Brewery",
            "gpt-test",
            "v1",
            5,
            TestContext.Current.CancellationToken
        );

        await using SqlConnection connection = new(fixture.ConnectionString);
        var started = await connection.QuerySingleAsync<(
            string EntityType,
            int RecordsRequested,
            string Status,
            DateTime? CompletedAt
        )>(
            """
            SELECT b.[EntityType], b.[RecordsRequested], s.[Name] AS [Status], b.[CompletedAt]
            FROM [Metadata].[GenerationBatch] b
            JOIN [Metadata].[GenerationBatchStatus] s ON s.[GenerationBatchStatusID] = b.[GenerationBatchStatusID]
            WHERE b.[GenerationBatchID] = @batchId;
            """,
            new { batchId }
        );

        started.EntityType.Should().Be("Brewery");
        started.RecordsRequested.Should().Be(5);
        started.Status.Should().Be("Running");
        started.CompletedAt.Should().BeNull();

        await service.CompleteGenerationBatchAsync(
            batchId,
            5,
            4,
            1,
            TestContext.Current.CancellationToken
        );

        var completed = await connection.QuerySingleAsync<(
            int RecordsGenerated,
            int RecordsAccepted,
            int RecordsRejected,
            string Status,
            DateTime? CompletedAt
        )>(
            """
            SELECT b.[RecordsGenerated], b.[RecordsAccepted], b.[RecordsRejected],
                   s.[Name] AS [Status], b.[CompletedAt]
            FROM [Metadata].[GenerationBatch] b
            JOIN [Metadata].[GenerationBatchStatus] s ON s.[GenerationBatchStatusID] = b.[GenerationBatchStatusID]
            WHERE b.[GenerationBatchID] = @batchId;
            """,
            new { batchId }
        );

        completed.RecordsGenerated.Should().Be(5);
        completed.RecordsAccepted.Should().Be(4);
        completed.RecordsRejected.Should().Be(1);
        completed.Status.Should().Be("Completed");
        completed.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task FailGenerationBatchAsync_MarksTheBatchFailedWithTheErrorMessage()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);

        Guid batchId = await service.BeginGenerationBatchAsync(
            "User",
            "mock",
            "v1",
            3,
            TestContext.Current.CancellationToken
        );

        await service.FailGenerationBatchAsync(
            batchId,
            "No personas are available for user generation.",
            TestContext.Current.CancellationToken
        );

        await using SqlConnection connection = new(fixture.ConnectionString);
        var failed = await connection.QuerySingleAsync<(
            string Status,
            string? ErrorMessage,
            DateTime? CompletedAt
        )>(
            """
            SELECT s.[Name] AS [Status], b.[ErrorMessage], b.[CompletedAt]
            FROM [Metadata].[GenerationBatch] b
            JOIN [Metadata].[GenerationBatchStatus] s ON s.[GenerationBatchStatusID] = b.[GenerationBatchStatusID]
            WHERE b.[GenerationBatchID] = @batchId;
            """,
            new { batchId }
        );

        failed.Status.Should().Be("Failed");
        failed.ErrorMessage.Should().Be("No personas are available for user generation.");
        failed.CompletedAt.Should().NotBeNull();
    }
}
