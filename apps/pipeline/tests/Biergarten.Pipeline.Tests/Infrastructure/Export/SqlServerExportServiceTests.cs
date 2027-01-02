using AwesomeAssertions;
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

    private static BreweryRecord BreweryIn(City city, string name, Guid ownerId, Guid requestId) =>
        new(
            new BreweryAddress(city, city.Longitude, city.Latitude, "12 Rue Saint-Paul", "H2Y 1G6"),
            new GeneratedBrewery(
                name,
                "An English description.",
                $"{name} Local",
                "Une description."
            ),
            ownerId,
            requestId,
            1998,
            "Brewpub",
            "https://brewery.example.com"
        );

    private static UserRecord UserIn(City city, string username, Guid requestId) =>
        new(
            city,
            new SampledName("Marie", "Tremblay", "F"),
            new GeneratedUser(username, "I drink saisons.", 0.62),
            $"{username}@example.test",
            new DateOnly(1991, 4, 17),
            requestId,
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"avatars/{username}",
            "$argon2id$v=19$m=65536,t=4,p=2$c2FsdA$aGFzaA"
        );

    private static async Task<Guid> BeginRequestAsync(
        SqlServerExportService service,
        string entityType,
        CancellationToken cancellationToken
    )
    {
        Guid batchId = await service.BeginGenerationBatchAsync(
            entityType,
            "mock",
            null,
            1,
            cancellationToken
        );
        return await service.BeginGenerationRequestAsync(batchId, null, cancellationToken);
    }

    private static async Task<Guid> SeedOwnerAsync(SqlServerExportService service)
    {
        Guid requestId = await BeginRequestAsync(
            service,
            "User",
            TestContext.Current.CancellationToken
        );
        UserRecord owner = UserIn(Montreal, "brewery_owner", requestId);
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
        Guid requestId = await BeginRequestAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );

        int breweryId = await service.ProcessBreweryAsync(
            BreweryIn(Montreal, "Harbourwall Brewing", ownerId, requestId),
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
    public async Task ProcessBreweryAsync_WritesFoundedYearTypeAndWebsite()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(cancellationToken);
        Guid ownerId = await SeedOwnerAsync(service);
        Guid requestId = await BeginRequestAsync(service, "Brewery", cancellationToken);

        int breweryId = await service.ProcessBreweryAsync(
            BreweryIn(Montreal, "Harbourwall Brewing", ownerId, requestId),
            cancellationToken
        );

        await using SqlConnection connection = new(fixture.ConnectionString);
        var row = await connection.QuerySingleAsync<(
            short FoundedYear,
            string BreweryType,
            string Website
        )>(
            """
            SELECT [FoundedYear], [BreweryType], [Website]
            FROM [Generated].[Brewery] WHERE [BreweryID] = @BreweryId;
            """,
            new { BreweryId = breweryId }
        );
        row.Should().Be(((short)1998, "Brewpub", "https://brewery.example.com"));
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
            Guid requestId = await BeginRequestAsync(service, "Brewery", cancellationToken);
            await service.ProcessBreweryAsync(
                BreweryIn(Montreal, name, ownerId, requestId),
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
        Guid requestId = await BeginRequestAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );

        SqlException exception = await Assert.ThrowsAsync<SqlException>(() =>
            service.ProcessBreweryAsync(
                BreweryIn(Montreal, "Ownerless", Guid.NewGuid(), requestId),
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
        Guid breweryRequestId = await BeginRequestAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );
        Guid secondRequestId = await BeginRequestAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );
        Guid thirdRequestId = await BeginRequestAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );
        Guid userRequestId = await BeginRequestAsync(
            service,
            "User",
            TestContext.Current.CancellationToken
        );

        await service.ProcessBreweryAsync(
            BreweryIn(Montreal, "First", ownerId, breweryRequestId),
            TestContext.Current.CancellationToken
        );
        await service.ProcessBreweryAsync(
            BreweryIn(Montreal, "Second", ownerId, secondRequestId),
            TestContext.Current.CancellationToken
        );
        await service.ProcessUserAsync(
            UserIn(Montreal, "marie", userRequestId),
            TestContext.Current.CancellationToken
        );
        await service.ProcessBreweryAsync(
            BreweryIn(Brussels, "Third", ownerId, thirdRequestId),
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
    public async Task ProcessUserAsync_WithACityFromAnEarlierRun_UpdatesAndReusesTheRow()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using (SqlServerExportService firstRun = CreateService())
        {
            await firstRun.InitializeAsync(cancellationToken);
            await SeedOwnerAsync(firstRun);
        }

        await using SqlConnection connection = new(fixture.ConnectionString);
        int firstCityId = await connection.QuerySingleAsync<int>(
            "SELECT [CityID] FROM [Reference].[City];"
        );

        await using SqlServerExportService secondRun = CreateService(truncate: false);
        await secondRun.InitializeAsync(cancellationToken);
        Guid requestId = await BeginRequestAsync(secondRun, "User", cancellationToken);
        int userId = await secondRun.ProcessUserAsync(
            UserIn(Montreal with { Latitude = 45.5 }, "marie", requestId),
            cancellationToken
        );

        var city = await connection.QuerySingleAsync<(int CityId, decimal Latitude)>(
            "SELECT [CityID], [Latitude] FROM [Reference].[City];"
        );
        int userCityId = await connection.QuerySingleAsync<int>(
            "SELECT [CityID] FROM [Generated].[User] WHERE [UserID] = @UserId;",
            new { UserId = userId }
        );
        city.Should().Be((firstCityId, 45.5m));
        userCityId.Should().Be(firstCityId);
    }

    [Fact]
    public async Task ProcessUserAsync_RoundTripsProfileAndDerivedFields()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        Guid requestId = await BeginRequestAsync(
            service,
            "User",
            TestContext.Current.CancellationToken
        );

        int userId = await service.ProcessUserAsync(
            UserIn(Montreal, "marie_saison", requestId),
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
    public async Task GetUserIdentitiesAsync_ReturnsTheUsersOfAnEarlierRun()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using SqlServerExportService first = CreateService();
        await first.InitializeAsync(cancellationToken);
        (await first.GetUserIdentitiesAsync(cancellationToken)).Should().BeEmpty();
        await SeedOwnerAsync(first);

        await using SqlServerExportService next = CreateService(truncate: false);
        await next.InitializeAsync(cancellationToken);

        (await next.GetUserIdentitiesAsync(cancellationToken))
            .Should()
            .Equal(new ExportedUserIdentity("brewery_owner", "brewery_owner@example.test"));
    }

    [Fact]
    public async Task ProcessUserAsync_WithAUsernameInUse_Throws()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(cancellationToken);
        await SeedOwnerAsync(service);
        Guid requestId = await BeginRequestAsync(service, "User", cancellationToken);
        UserRecord duplicate = UserIn(Montreal, "brewery_owner", requestId) with
        {
            Email = "other@example.test",
        };

        SqlException exception = await Assert.ThrowsAsync<SqlException>(() =>
            service.ProcessUserAsync(duplicate, cancellationToken)
        );

        exception.Message.Should().Contain("AK_GeneratedUserUsername");
    }

    [Fact]
    public async Task InitializeAsync_WithTruncate_ClearsPreviousRunAndReseedsIdentity()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using (SqlServerExportService first = CreateService())
        {
            await first.InitializeAsync(TestContext.Current.CancellationToken);
            Guid ownerId = await SeedOwnerAsync(first);
            Guid requestId = await BeginRequestAsync(
                first,
                "Brewery",
                TestContext.Current.CancellationToken
            );
            await first.ProcessBreweryAsync(
                BreweryIn(Montreal, "Stale", ownerId, requestId),
                TestContext.Current.CancellationToken
            );
        }

        await using SqlServerExportService second = CreateService();
        await second.InitializeAsync(TestContext.Current.CancellationToken);
        Guid secondOwnerId = await SeedOwnerAsync(second);
        Guid secondRequestId = await BeginRequestAsync(
            second,
            "Brewery",
            TestContext.Current.CancellationToken
        );

        int breweryId = await second.ProcessBreweryAsync(
            BreweryIn(Montreal, "Fresh", secondOwnerId, secondRequestId),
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
        Guid requestId = await BeginRequestAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );

        BreweryRecord bad = BreweryIn(Montreal, "Doomed", ownerId, requestId) with
        {
            Address = BreweryIn(Montreal, "Doomed", ownerId, requestId).Address with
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
                BreweryIn(Montreal, "Too early", Guid.NewGuid(), Guid.NewGuid()),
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
        Guid requestId
    ) =>
        new(
            breweryId,
            style,
            new GeneratedBeer(name, "A tart, salty wheat beer.", 4.5m, 8),
            requestId
        );

    /// <summary>
    ///     Exports the Gose style and one brewery, and returns the brewery ID and the ID of a beer
    ///     request.
    /// </summary>
    private async Task<(int BreweryId, Guid BeerRequestId)> SeedBreweryAsync(
        SqlServerExportService service
    )
    {
        await service.ExportBeerStylesAsync([Gose], TestContext.Current.CancellationToken);
        Guid ownerId = await SeedOwnerAsync(service);
        Guid breweryRequestId = await BeginRequestAsync(
            service,
            "Brewery",
            TestContext.Current.CancellationToken
        );
        int breweryId = await service.ProcessBreweryAsync(
            BreweryIn(Montreal, "Harbourwall Brewing", ownerId, breweryRequestId),
            TestContext.Current.CancellationToken
        );
        Guid beerRequestId = await BeginRequestAsync(
            service,
            "Beer",
            TestContext.Current.CancellationToken
        );
        return (breweryId, beerRequestId);
    }

    [Fact]
    public async Task ProcessBeerAsync_WritesBeerLinkedToBreweryAndStyle()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);
        (int breweryId, Guid requestId) = await SeedBreweryAsync(service);

        int beerId = await service.ProcessBeerAsync(
            BeerFor(breweryId, Gose, "Salt Spray Gose", requestId),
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
        (int breweryId, Guid requestId) = await SeedBreweryAsync(service);
        BeerStyle unknown = new("No Such Style", "Not exported.", null, null, null, null, null);

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
                service.ProcessBeerAsync(
                    BeerFor(breweryId, unknown, "Orphan Ale", requestId),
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
        (_, Guid requestId) = await SeedBreweryAsync(service);

        await Assert.ThrowsAsync<SqlException>(() =>
            service.ProcessBeerAsync(
                BeerFor(int.MaxValue, Gose, "Orphan Ale", requestId),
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
        (int breweryId, Guid requestId) = await SeedBreweryAsync(service);
        BeerRecord bad = BeerFor(breweryId, Gose, "Too Strong", requestId) with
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
            (int firstBreweryId, Guid firstRequestId) = await SeedBreweryAsync(first);
            await first.ProcessBeerAsync(
                BeerFor(firstBreweryId, Gose, "First Run Gose", firstRequestId),
                TestContext.Current.CancellationToken
            );
        }

        await using SqlServerExportService second = CreateService();
        await second.InitializeAsync(TestContext.Current.CancellationToken);
        (int breweryId, Guid requestId) = await SeedBreweryAsync(second);
        int beerId = await second.ProcessBeerAsync(
            BeerFor(breweryId, Gose, "Second Run Gose", requestId),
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
                BeerFor(1, Gose, "Too early", Guid.NewGuid()),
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
            null,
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
            null,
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

    [Fact]
    public async Task BeginGenerationBatchAsync_WithTheSameSystemPrompt_SharesOneRow()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        string systemPrompt = $"Décris une brasserie. {Guid.NewGuid()}";
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        Guid first;
        await using (SqlServerExportService service = CreateService())
        {
            await service.InitializeAsync(cancellationToken);
            first = await service.BeginGenerationBatchAsync(
                "Brewery",
                "gpt-test",
                systemPrompt,
                1,
                cancellationToken
            );
        }

        await using SqlServerExportService next = CreateService(truncate: false);
        await next.InitializeAsync(cancellationToken);
        Guid second = await next.BeginGenerationBatchAsync(
            "Brewery",
            "gpt-test",
            systemPrompt,
            1,
            cancellationToken
        );
        Guid changed = await next.BeginGenerationBatchAsync(
            "Brewery",
            "gpt-test",
            systemPrompt + " changed",
            1,
            cancellationToken
        );

        (int Id, string Content) firstPrompt = await ReadSystemPromptAsync(first);
        (int Id, string Content) changedPrompt = await ReadSystemPromptAsync(changed);
        firstPrompt.Content.Should().Be(systemPrompt);
        (await ReadSystemPromptAsync(second)).Should().Be(firstPrompt);
        changedPrompt.Id.Should().NotBe(firstPrompt.Id);
        changedPrompt.Content.Should().Be(systemPrompt + " changed");
    }

    private async Task<(int Id, string Content)> ReadSystemPromptAsync(Guid batchId)
    {
        await using SqlConnection connection = new(fixture.ConnectionString);
        return await connection.QuerySingleAsync<(int, string)>(
            """
            SELECT p.[SystemPromptID], p.[Content]
            FROM [Metadata].[GenerationBatch] b
            JOIN [Metadata].[SystemPrompt] p ON p.[SystemPromptID] = b.[SystemPromptID]
            WHERE b.[GenerationBatchID] = @batchId;
            """,
            new { batchId }
        );
    }

    [Fact]
    public async Task InitializeAsync_WithTruncate_ClearsRequestsAndKeepsSystemPrompts()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        string systemPrompt = $"Kept prompt {Guid.NewGuid()}";
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using (SqlServerExportService first = CreateService())
        {
            await first.InitializeAsync(cancellationToken);
            Guid batchId = await first.BeginGenerationBatchAsync(
                "User",
                "gpt-test",
                systemPrompt,
                1,
                cancellationToken
            );
            await first.BeginGenerationRequestAsync(batchId, "Old prompt", cancellationToken);
        }

        await using SqlServerExportService second = CreateService();
        await second.InitializeAsync(cancellationToken);

        await using SqlConnection connection = new(fixture.ConnectionString);
        int requestCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Metadata].[GenerationRequest];"
        );
        int promptCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM [Metadata].[SystemPrompt] WHERE [Content] = @systemPrompt;",
            new { systemPrompt }
        );
        requestCount.Should().Be(0);
        promptCount.Should().Be(1);
    }

    [Fact]
    public async Task FailGenerationRequestAsync_KeepsThePromptAndTheError()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        string userPrompt = "## CITY:\nMontréal\n" + new string('x', 10_000);
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(cancellationToken);
        Guid batchId = await service.BeginGenerationBatchAsync(
            "User",
            "gpt-test",
            "System prompt",
            1,
            cancellationToken
        );
        Guid requestId = await service.BeginGenerationRequestAsync(
            batchId,
            userPrompt,
            cancellationToken
        );

        await service.FailGenerationRequestAsync(requestId, "Invalid reply.", cancellationToken);

        await using SqlConnection connection = new(fixture.ConnectionString);
        var row = await connection.QuerySingleAsync<(
            Guid BatchId,
            string UserPrompt,
            string ErrorMessage
        )>(
            """
            SELECT [GenerationBatchID], [UserPrompt], [ErrorMessage]
            FROM [Metadata].[GenerationRequest]
            WHERE [GenerationRequestID] = @requestId;
            """,
            new { requestId }
        );
        row.BatchId.Should().Be(batchId);
        row.UserPrompt.Should().Be(userPrompt);
        row.ErrorMessage.Should().Be("Invalid reply.");
    }

    [Fact]
    public async Task FailGenerationRequestAsync_WithAnUnknownRequest_Throws()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        Guid requestId = Guid.NewGuid();
        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
                service.FailGenerationRequestAsync(
                    requestId,
                    "Invalid reply.",
                    TestContext.Current.CancellationToken
                )
        );

        exception.Message.Should().Contain(requestId.ToString());
    }

    [Fact]
    public async Task ProcessUserAsync_WithAnUnknownRequest_Throws()
    {
        Assert.SkipWhen(fixture.SkipReason is not null, fixture.SkipReason ?? string.Empty);

        await using SqlServerExportService service = CreateService();
        await service.InitializeAsync(TestContext.Current.CancellationToken);

        SqlException exception = await Assert.ThrowsAsync<SqlException>(() =>
            service.ProcessUserAsync(
                UserIn(Montreal, "no_request", Guid.NewGuid()),
                TestContext.Current.CancellationToken
            )
        );

        exception.Message.Should().Contain("FK_GeneratedUser_GenerationRequest");
    }
}
