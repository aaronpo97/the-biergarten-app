using System.Data.Common;
using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.CuratedData;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Pipeline.Infrastructure.Options;
using Biergarten.Pipeline.Orchestration;
using Biergarten.Pipeline.Orchestration.Stages;
using Biergarten.Pipeline.Orchestration.Strategies;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Moq;

namespace Biergarten.Pipeline.Tests.Orchestration;

public class PipelineOrchestratorTests
{
    private static City CityIn(string name, string iso3166_1 = "CA") =>
        new(
            name,
            "Quebec",
            "CA-QC",
            "Canada",
            iso3166_1,
            -73.5673,
            45.5017,
            ["fr"],
            PostalCodeSpec.Empty,
            [TestSources.Article(name)],
            [TestSources.GeoNames]
        );

    private static readonly BeerStyle[] BeerStyles =
    [
        new("Gose", "Sour.", null, 4.2m, 4.8m, 5, 15),
        new("Sahti", "Farmhouse.", null, 7.0m, 8.5m, 0, 15),
        new("Porter", "Dark.", null, 4.0m, 6.0m, 20, 40),
        new("Saison", "Spicy.", null, 5.0m, 7.0m, 20, 35),
    ];

    private static Mock<ICuratedDataService> CuratedData(params City[] cities)
    {
        Mock<ICuratedDataService> mock = new();
        mock.Setup(service => service.LoadCities()).Returns(cities);
        mock.Setup(service => service.LoadPersonas())
            .Returns([new UserPersona("Hophead", "Chases hops.", ["IPA"])]);
        mock.Setup(service => service.LoadForenamesByCountry())
            .Returns(
                new Dictionary<string, IReadOnlyList<ForenameEntry>>
                {
                    ["CA"] = [new ForenameEntry("Marie", "F")],
                }
            );
        mock.Setup(service => service.LoadSurnamesByCountry())
            .Returns(new Dictionary<string, IReadOnlyList<string>> { ["CA"] = ["Tremblay"] });
        mock.Setup(service => service.LoadBeerStyles()).Returns(BeerStyles);

        return mock;
    }

    private static ApplicationOptions OptionsFor(
        int locationCount,
        int? seed = 7,
        int beersPerBrewery = 3
    ) =>
        new(
            new GeneratorOptions(GeneratorBackend.Mock, "mock", null, null, 1.0f, 0.95f),
            new PipelineOptions("prompts", locationCount, seed, true, false, beersPerBrewery)
        );

    private static Mock<IUserAccountProvisioner> UserAccountProvisioner()
    {
        Mock<IUserAccountProvisioner> mock = new();
        mock.Setup(p => p.ProvisionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() =>
                new ProvisionedUserAccount(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    $"avatars/{Guid.NewGuid()}",
                    "$argon2id$v=19$m=65536,t=4,p=2$c2FsdA$aGFzaA"
                )
            );
        return mock;
    }

    private static PipelineOrchestrator Build(
        Mock<ICuratedDataService> curatedData,
        Mock<IExportService> exporter,
        ApplicationOptions options,
        IEnrichmentService? enrichment = null,
        IAddressService? addresses = null,
        IDataGenerator? generator = null,
        IUserAccountProvisioner? userAccountProvisioner = null,
        IBreweryOwnerStrategy? breweryOwnerStrategy = null,
        IReadOnlyList<ExportedUserIdentity>? existingUsers = null,
        ICitySamplingStrategy? citySamplingStrategy = null,
        IUserPersonaStrategy? userPersonaStrategy = null,
        IBeerStyleStrategy? beerStyleStrategy = null,
        IFoundedYearStrategy? foundedYearStrategy = null,
        IBreweryTypeStrategy? breweryTypeStrategy = null
    )
    {
        exporter
            .Setup(e => e.GetUserIdentitiesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUsers ?? []);
        // One Random for every strategy, as in Program.cs.
        Random random = new(1);
        IDataGenerator dataGenerator = generator ?? new MockDataGenerator();
        PipelineServices services = new(
            curatedData.Object,
            enrichment ?? new MockEnrichmentService(),
            dataGenerator,
            addresses ?? new MockAddressService(),
            exporter.Object,
            userAccountProvisioner ?? UserAccountProvisioner().Object
        );
        PipelineStrategies strategies = new(
            breweryOwnerStrategy ?? new RoundRobinBreweryOwnerStrategy(),
            citySamplingStrategy ?? new RandomCitySamplingStrategy(random),
            userPersonaStrategy ?? new RandomUserPersonaStrategy(random),
            beerStyleStrategy ?? new RandomBeerStyleStrategy(random),
            foundedYearStrategy ?? new RandomFoundedYearStrategy(random),
            breweryTypeStrategy ?? new ShuffledBreweryTypeStrategy(random)
        );
        BatchRunner batches = new(exporter.Object, dataGenerator);
        FakeTimeProvider time = new(new DateTimeOffset(2026, 11, 8, 0, 0, 0, TimeSpan.Zero));
        return new(
            services,
            strategies,
            options,
            new UserStage(
                services,
                strategies,
                batches,
                random,
                time,
                NullLogger<UserStage>.Instance
            ),
            new BreweryStage(
                services,
                strategies,
                batches,
                random,
                NullLogger<BreweryStage>.Instance
            ),
            new BeerStage(services, strategies, batches, NullLogger<BeerStage>.Instance),
            NullLogger<PipelineOrchestrator>.Instance
        );
    }

    [Fact]
    public async Task RunAsync_WhenTheDatabaseHasTheSameUser_AddsANumberToTheUsernameAndEmail()
    {
        List<UserRecord> users = [];
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e => e.ProcessUserAsync(It.IsAny<UserRecord>(), It.IsAny<CancellationToken>()))
            .Callback((UserRecord record, CancellationToken _) => users.Add(record));
        Mock<ICuratedDataService> curatedData = CuratedData(CityIn("Montréal"));

        await Build(curatedData, exporter, OptionsFor(1))
            .RunAsync(TestContext.Current.CancellationToken);
        UserRecord first = users.Single();
        ExportedUserIdentity existing = new(
            first.Profile.Username.ToUpperInvariant(),
            first.Email.ToUpperInvariant()
        );
        await Build(curatedData, exporter, OptionsFor(1), existingUsers: [existing])
            .RunAsync(TestContext.Current.CancellationToken);

        users.Should().HaveCount(2);
        users[1].Profile.Username.Should().Be($"{first.Profile.Username}_2");
        users[1].Email.Should().Be("marie.tremblay_2@thebiergarten.app");
    }

    [Fact]
    public async Task RunAsync_WhenTheUserIdentitiesCannotBeRead_FailsTheUserBatch()
    {
        Mock<IExportService> exporter = new();
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(1)
        );
        exporter
            .Setup(e => e.GetUserIdentitiesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("read failed"));

        Func<Task> run = () => orchestrator.RunAsync(TestContext.Current.CancellationToken);

        await run.Should().ThrowAsync<InvalidOperationException>().WithMessage("read failed");
        exporter.Verify(
            e =>
                e.FailGenerationBatchAsync(
                    It.IsAny<Guid>(),
                    "read failed",
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task RunAsync_GeneratesOneBreweryAndOneUserPerCity()
    {
        Mock<IExportService> exporter = new();
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal"), CityIn("Quebec City")),
            exporter,
            OptionsFor(2)
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.BreweriesGenerated.Should().Be(2);
        result.UsersGenerated.Should().Be(2);
        result.Skipped.Should().Be(0);

        exporter.Verify(
            e => e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2)
        );
        exporter.Verify(
            e => e.ProcessUserAsync(It.IsAny<UserRecord>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2)
        );
    }

    [Fact]
    public async Task RunAsync_InitializesAndFinalizesTheExporter()
    {
        Mock<IExportService> exporter = new();
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(1)
        );

        await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        exporter.Verify(e => e.InitializeAsync(It.IsAny<CancellationToken>()), Times.Once);
        exporter.Verify(e => e.FinalizeAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RunAsync_SamplesNoMoreCitiesThanTheDatasetHolds()
    {
        Mock<IExportService> exporter = new();
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(locationCount: 50)
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.CitiesSampled.Should().Be(1);
    }

    [Fact]
    public async Task RunAsync_SamplesWithoutReplacement()
    {
        City[] cities = [.. Enumerable.Range(0, 20).Select(i => CityIn($"City{i}"))];
        Mock<IExportService> exporter = new();
        List<string> exported = [];

        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .Callback<BreweryRecord, CancellationToken>(
                (r, _) => exported.Add(r.Address.City.CityName)
            )
            .ReturnsAsync(1);

        PipelineOrchestrator orchestrator = Build(
            CuratedData(cities),
            exporter,
            OptionsFor(locationCount: 20)
        );

        await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        exported.Should().OnlyHaveUniqueItems();
        exported.Should().HaveCount(20);
    }

    [Fact]
    public async Task RunAsync_WhenEnrichmentThrows_SkipsTheBreweriesButKeepsTheUsers()
    {
        Mock<IEnrichmentService> enrichment = new();
        enrichment
            .Setup(e => e.GetLocationContextAsync(It.IsAny<City>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("wikipedia is down"));

        Mock<IExportService> exporter = new();
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal"), CityIn("Quebec City")),
            exporter,
            OptionsFor(2),
            enrichment.Object
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.CitiesEnriched.Should().Be(0);
        result.BreweriesGenerated.Should().Be(0);
        result.UsersGenerated.Should().Be(2);
        result.Skipped.Should().Be(2);

        exporter.Verify(e => e.FinalizeAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RunAsync_WhenEnrichmentThrowsForOneCity_GivesThatCityUsersButNoBrewery()
    {
        City failing = CityIn("Montréal");
        City working = CityIn("Quebec City");
        MockEnrichmentService fallback = new();
        Mock<IEnrichmentService> enrichment = new();
        enrichment
            .Setup(e => e.GetLocationContextAsync(It.IsAny<City>(), It.IsAny<CancellationToken>()))
            .Returns(
                (City city, CancellationToken token) =>
                    city == failing
                        ? throw new EnrichmentException(city.CityName, null, "revision deleted")
                        : fallback.GetLocationContextAsync(city, token)
            );
        List<UserRecord> users = [];
        List<BreweryRecord> breweries = [];
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e => e.ProcessUserAsync(It.IsAny<UserRecord>(), It.IsAny<CancellationToken>()))
            .Callback((UserRecord record, CancellationToken _) => users.Add(record));
        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .Callback((BreweryRecord record, CancellationToken _) => breweries.Add(record));

        PipelineResult result = await Build(
                CuratedData(failing, working),
                exporter,
                OptionsFor(2),
                enrichment.Object
            )
            .RunAsync(TestContext.Current.CancellationToken);

        users.Select(user => user.City.CityName).Should().BeEquivalentTo("Montréal", "Quebec City");
        breweries.Select(brewery => brewery.Address.City.CityName).Should().Equal("Quebec City");
        result.Skipped.Should().Be(1);
    }

    [Fact]
    public async Task RunAsync_WhenExportThrowsForOneCity_StillProcessesTheRest()
    {
        Mock<IExportService> exporter = new();
        exporter
            .SetupSequence(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(new InvalidOperationException("constraint violation"))
            .ReturnsAsync(2);

        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal"), CityIn("Quebec City")),
            exporter,
            OptionsFor(2)
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.BreweriesGenerated.Should().Be(1);
        result.Skipped.Should().Be(1);
    }

    [Fact]
    public async Task RunAsync_WhenNoNamesExistForTheCountry_SkipsUserButStillGeneratesBrewery()
    {
        Mock<IExportService> exporter = new();
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Reykjavík", "IS"), CityIn("Montréal")),
            exporter,
            OptionsFor(2)
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.UsersGenerated.Should().Be(1);
        result.BreweriesGenerated.Should().Be(2);
    }

    [Fact]
    public async Task RunAsync_AssignsEachBreweryTheOwnerThatTheStrategySelects()
    {
        List<UserRecord> users = [];
        List<BreweryRecord> breweries = [];
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e => e.ProcessUserAsync(It.IsAny<UserRecord>(), It.IsAny<CancellationToken>()))
            .Callback((UserRecord record, CancellationToken _) => users.Add(record));
        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .Callback((BreweryRecord record, CancellationToken _) => breweries.Add(record));
        Mock<IBreweryOwnerStrategy> strategy = new();
        strategy
            .Setup(s => s.SelectOwner(It.IsAny<IReadOnlyList<UserRecord>>(), It.IsAny<int>()))
            .Returns((IReadOnlyList<UserRecord> candidates, int _) => candidates[^1]);

        await Build(
                CuratedData(CityIn("Montréal"), CityIn("Quebec City")),
                exporter,
                OptionsFor(2),
                breweryOwnerStrategy: strategy.Object
            )
            .RunAsync(TestContext.Current.CancellationToken);

        breweries.Should().HaveCount(2);
        breweries
            .Should()
            .OnlyContain(record => record.PostedByUserAccountId == users[1].UserAccountId);
        strategy.Verify(s => s.SelectOwner(It.IsAny<IReadOnlyList<UserRecord>>(), 0), Times.Once);
        strategy.Verify(s => s.SelectOwner(It.IsAny<IReadOnlyList<UserRecord>>(), 1), Times.Once);
    }

    [Fact]
    public async Task RunAsync_WhenAUserExportFails_DoesNotOfferThatUserAsAnOwner()
    {
        List<UserRecord> attempted = [];
        List<BreweryRecord> breweries = [];
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e => e.ProcessUserAsync(It.IsAny<UserRecord>(), It.IsAny<CancellationToken>()))
            .Returns(
                (UserRecord record, CancellationToken _) =>
                {
                    attempted.Add(record);
                    return attempted.Count == 1
                        ? throw new InvalidOperationException("constraint violation")
                        : Task.FromResult(attempted.Count);
                }
            );
        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .Callback((BreweryRecord record, CancellationToken _) => breweries.Add(record));

        await Build(CuratedData(CityIn("Montréal"), CityIn("Quebec City")), exporter, OptionsFor(2))
            .RunAsync(TestContext.Current.CancellationToken);

        breweries.Should().HaveCount(2);
        breweries
            .Should()
            .OnlyContain(record => record.PostedByUserAccountId == attempted[1].UserAccountId);
    }

    [Fact]
    public async Task RunAsync_WhenNoUserIsExported_FailsTheBreweryBatch()
    {
        Guid breweryBatchId = Guid.NewGuid();
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e =>
                e.BeginGenerationBatchAsync(
                    "Brewery",
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(breweryBatchId);

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
                Build(CuratedData(CityIn("Reykjavík", "IS")), exporter, OptionsFor(1))
                    .RunAsync(TestContext.Current.CancellationToken)
        );

        exception.Message.Should().Contain("exported no users");
        exporter.Verify(
            e =>
                e.FailGenerationBatchAsync(
                    breweryBatchId,
                    exception.Message,
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        exporter.Verify(
            e => e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task RunAsync_WhenTheOwnerStrategyThrows_FailsTheRun()
    {
        Mock<IBreweryOwnerStrategy> strategy = new();
        strategy
            .Setup(s => s.SelectOwner(It.IsAny<IReadOnlyList<UserRecord>>(), It.IsAny<int>()))
            .Throws(new InvalidOperationException("no owner"));

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
                Build(
                        CuratedData(CityIn("Montréal")),
                        new Mock<IExportService>(),
                        OptionsFor(1),
                        breweryOwnerStrategy: strategy.Object
                    )
                    .RunAsync(TestContext.Current.CancellationToken)
        );

        exception.Message.Should().Be("no owner");
    }

    [Fact]
    public async Task RunAsync_WhenGeocodingFails_UsesAPlaceholderAddress()
    {
        Mock<IAddressService> addresses = new();
        addresses
            .Setup(a =>
                a.ReverseGeocodeAsync(
                    It.IsAny<double>(),
                    It.IsAny<double>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync((AddressLookupResult?)null);

        Mock<IExportService> exporter = new();
        BreweryRecord? captured = null;
        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .Callback<BreweryRecord, CancellationToken>((r, _) => captured = r)
            .ReturnsAsync(1);

        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(1),
            addresses: addresses.Object
        );

        await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        captured!.Address.AddressLine1.Should().Be("Address unavailable");
        captured.Address.PostalCode.Should().BeEmpty();
    }

    [Fact]
    public async Task RunAsync_ExportsTheCuratedBeerStyles()
    {
        BeerStyle[] styles = [new("Gose", "A sour wheat beer.", null, 4.2m, 4.8m, 5, 15)];
        Mock<ICuratedDataService> curatedData = CuratedData(CityIn("Montréal"));
        curatedData.Setup(service => service.LoadBeerStyles()).Returns(styles);

        Mock<IExportService> exporter = new();
        PipelineOrchestrator orchestrator = Build(
            curatedData,
            exporter,
            OptionsFor(1, beersPerBrewery: 1)
        );

        await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        exporter.Verify(
            e => e.ExportBeerStylesAsync(styles, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task RunAsync_TracksOneGenerationBatchPerEntityType()
    {
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e =>
                e.BeginGenerationBatchAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(Guid.NewGuid());

        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal"), CityIn("Quebec City")),
            exporter,
            OptionsFor(2)
        );

        await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        exporter.Verify(
            e =>
                e.BeginGenerationBatchAsync("User", "mock", null, 2, It.IsAny<CancellationToken>()),
            Times.Once
        );
        exporter.Verify(
            e =>
                e.BeginGenerationBatchAsync(
                    "Brewery",
                    "mock",
                    null,
                    2,
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        exporter.Verify(
            e =>
                e.BeginGenerationBatchAsync("Beer", "mock", null, 6, It.IsAny<CancellationToken>()),
            Times.Once
        );
        exporter.Verify(
            e =>
                e.CompleteGenerationBatchAsync(
                    It.IsAny<Guid>(),
                    2,
                    2,
                    0,
                    It.IsAny<CancellationToken>()
                ),
            Times.Exactly(2)
        );
        exporter.Verify(
            e =>
                e.CompleteGenerationBatchAsync(
                    It.IsAny<Guid>(),
                    6,
                    6,
                    0,
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task RunAsync_GeneratesTheConfiguredNumberOfBeersPerBrewery()
    {
        Mock<IExportService> exporter = new();
        int nextBreweryId = 100;
        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(() => nextBreweryId++);
        List<BeerRecord> beers = [];
        exporter
            .Setup(e => e.ProcessBeerAsync(It.IsAny<BeerRecord>(), It.IsAny<CancellationToken>()))
            .Callback<BeerRecord, CancellationToken>((record, _) => beers.Add(record))
            .ReturnsAsync(1);
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal"), CityIn("Quebec City")),
            exporter,
            OptionsFor(2, beersPerBrewery: 2)
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.BeersGenerated.Should().Be(4);
        result.Skipped.Should().Be(0);
        beers.Select(record => record.BreweryId).Should().BeEquivalentTo([100, 100, 101, 101]);
        foreach (IGrouping<int, BeerRecord> group in beers.GroupBy(record => record.BreweryId))
            group.Select(record => record.Style.StyleName).Should().OnlyHaveUniqueItems();
        beers.Should().OnlyContain(record => record.Beer.Abv >= record.Style.MinAbv);
        beers.Should().OnlyContain(record => record.Beer.Abv <= record.Style.MaxAbv);
        beers.Should().OnlyContain(record => record.Beer.Ibu >= record.Style.MinIbu);
        beers.Should().OnlyContain(record => record.Beer.Ibu <= record.Style.MaxIbu);
    }

    [Fact]
    public async Task RunAsync_WhenABeerExportThrows_SkipsThatBeerAndKeepsGoing()
    {
        Mock<IExportService> exporter = new();
        exporter
            .SetupSequence(e =>
                e.ProcessBeerAsync(It.IsAny<BeerRecord>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(new InvalidOperationException("constraint violation"))
            .ReturnsAsync(1)
            .ReturnsAsync(2);
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(1)
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.BeersGenerated.Should().Be(2);
        result.BeersSkipped.Should().Be(1);
        result.Skipped.Should().Be(0);
        exporter.Verify(
            e =>
                e.CompleteGenerationBatchAsync(
                    It.IsAny<Guid>(),
                    3,
                    2,
                    1,
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task RunAsync_WithFewerStylesThanBeersPerBrewery_FailsBeforeAnyGeneration()
    {
        Mock<IExportService> exporter = new();
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(1, beersPerBrewery: 5)
        );

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
                orchestrator.RunAsync(TestContext.Current.CancellationToken)
        );

        exception.Message.Should().Contain("5").And.Contain("4");
        exporter.Verify(e => e.InitializeAsync(It.IsAny<CancellationToken>()), Times.Never);
        exporter.Verify(
            e =>
                e.BeginGenerationBatchAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }

    [Fact]
    public async Task RunAsync_WhenABeerExportHitsADatabaseError_FailsTheBeerBatch()
    {
        Guid beerBatchId = Guid.NewGuid();
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e =>
                e.BeginGenerationBatchAsync(
                    "Beer",
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(beerBatchId);
        exporter
            .Setup(e => e.ProcessBeerAsync(It.IsAny<BeerRecord>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TestDbException("connection lost"));
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(1)
        );

        await Assert.ThrowsAsync<TestDbException>(() =>
            orchestrator.RunAsync(TestContext.Current.CancellationToken)
        );

        exporter.Verify(
            e =>
                e.FailGenerationBatchAsync(
                    beerBatchId,
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task RunAsync_WhenEveryBeerFails_FailsTheBeerBatch()
    {
        Guid beerBatchId = Guid.NewGuid();
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e =>
                e.BeginGenerationBatchAsync(
                    "Beer",
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(beerBatchId);
        exporter
            .Setup(e => e.ProcessBeerAsync(It.IsAny<BeerRecord>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("no style row"));
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(1)
        );

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
                orchestrator.RunAsync(TestContext.Current.CancellationToken)
        );

        exception.Message.Should().Contain("all 3");
        exporter.Verify(
            e =>
                e.FailGenerationBatchAsync(
                    beerBatchId,
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    private sealed class TestDbException(string message) : DbException(message);

    private static Mock<IDataGenerator> EndpointFailingGenerator()
    {
        GenerationEndpointException failure = new(
            "payload",
            "gpt-5",
            new HttpRequestException("HTTP 400 unsupported_parameter top_p")
        );
        Mock<IDataGenerator> generator = new();
        generator.SetupGet(g => g.ModelName).Returns("gpt-5");
        generator.SetupGet(g => g.UserSystemPrompt).Returns("u");
        generator.SetupGet(g => g.BrewerySystemPrompt).Returns("b");
        generator.SetupGet(g => g.BeerSystemPrompt).Returns("r");
        generator
            .Setup(g =>
                g.PrepareUser(It.IsAny<City>(), It.IsAny<UserPersona>(), It.IsAny<SampledName>())
            )
            .Returns(
                new GenerationCall<GeneratedUser>(
                    "user prompt",
                    _ => Task.FromException<GeneratedUser>(failure)
                )
            );
        generator
            .Setup(g => g.PrepareBrewery(It.IsAny<EnrichedCity>(), It.IsAny<BreweryBrief>()))
            .Returns(
                new GenerationCall<GeneratedBrewery>(
                    "brewery prompt",
                    _ => Task.FromException<GeneratedBrewery>(failure)
                )
            );
        return generator;
    }

    [Fact]
    public async Task RunAsync_WhenTheChatEndpointFails_FailsTheRunOnTheFirstCity()
    {
        Mock<IDataGenerator> generator = EndpointFailingGenerator();
        Mock<IExportService> exporter = new();
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal"), CityIn("Quebec City")),
            exporter,
            OptionsFor(2),
            generator: generator.Object
        );

        await Assert.ThrowsAsync<GenerationEndpointException>(() =>
            orchestrator.RunAsync(TestContext.Current.CancellationToken)
        );

        generator.Verify(
            g => g.PrepareUser(It.IsAny<City>(), It.IsAny<UserPersona>(), It.IsAny<SampledName>()),
            Times.Once
        );
        exporter.Verify(
            e =>
                e.FailGenerationBatchAsync(
                    It.IsAny<Guid>(),
                    It.Is<string>(message => message.Contains("top_p")),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        exporter.Verify(e => e.FinalizeAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RunAsync_WhenTheChatEndpointFails_KeepsThePromptsAndTheError()
    {
        Guid batchId = Guid.NewGuid();
        Guid requestId = Guid.NewGuid();
        Mock<IExportService> exporter = new(MockBehavior.Loose);
        exporter
            .Setup(e =>
                e.BeginGenerationBatchAsync(
                    "User",
                    "gpt-5",
                    "u",
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(batchId);
        exporter
            .Setup(e =>
                e.BeginGenerationRequestAsync(batchId, "user prompt", It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(requestId);
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(1),
            generator: EndpointFailingGenerator().Object
        );

        await Assert.ThrowsAsync<GenerationEndpointException>(() =>
            orchestrator.RunAsync(TestContext.Current.CancellationToken)
        );

        exporter.Verify(
            e =>
                e.FailGenerationRequestAsync(
                    requestId,
                    It.Is<string>(message => message.Contains("top_p")),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task RunAsync_GivesEachBeerTheEarlierNamesFromItsOwnBrewery()
    {
        MockDataGenerator mock = new();
        List<(string Brewery, string[] UsedNames)> calls = [];
        int beerNumber = 0;
        Mock<IDataGenerator> generator = new();
        generator.SetupGet(g => g.ModelName).Returns("stub");
        generator
            .Setup(g =>
                g.PrepareUser(It.IsAny<City>(), It.IsAny<UserPersona>(), It.IsAny<SampledName>())
            )
            .Returns(mock.PrepareUser);
        generator
            .Setup(g => g.PrepareBrewery(It.IsAny<EnrichedCity>(), It.IsAny<BreweryBrief>()))
            .Returns(mock.PrepareBrewery);
        generator
            .Setup(g =>
                g.PrepareBeer(
                    It.IsAny<ExportedBrewery>(),
                    It.IsAny<BeerStyle>(),
                    It.IsAny<IReadOnlyCollection<string>>()
                )
            )
            .Returns(
                (ExportedBrewery brewery, BeerStyle _, IReadOnlyCollection<string> usedNames) =>
                {
                    calls.Add((brewery.City.CityName, [.. usedNames]));
                    GeneratedBeer beer = new($"Beer {++beerNumber}", "d", 4.5m, 8);
                    // The first beer fails, so a later beer can use its name.
                    return new GenerationCall<GeneratedBeer>(
                        null,
                        _ =>
                            beer.Name == "Beer 1"
                                ? Task.FromException<GeneratedBeer>(
                                    new InvalidOperationException("invalid beer")
                                )
                                : Task.FromResult(beer)
                    );
                }
            );

        await Build(
                CuratedData(CityIn("Montréal"), CityIn("Quebec City")),
                new Mock<IExportService>(),
                OptionsFor(2),
                generator: generator.Object
            )
            .RunAsync(TestContext.Current.CancellationToken);

        calls.Should().HaveCount(6);
        calls[..3].Select(call => call.Brewery).Distinct().Should().ContainSingle();
        calls[3].Brewery.Should().NotBe(calls[0].Brewery);
        calls[0].UsedNames.Should().BeEmpty();
        calls[1].UsedNames.Should().BeEmpty();
        calls[2].UsedNames.Should().Equal("Beer 2");
        calls[3].UsedNames.Should().BeEmpty();
        calls[4].UsedNames.Should().Equal("Beer 4");
        calls[5].UsedNames.Should().Equal("Beer 4", "Beer 5");
    }

    [Fact]
    public async Task RunAsync_SetsTheRequestIdOnEachRecord()
    {
        List<Guid> requestIds = [];
        List<Guid> recordRequestIds = [];
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e =>
                e.BeginGenerationRequestAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<string?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(() =>
            {
                Guid requestId = Guid.NewGuid();
                requestIds.Add(requestId);
                return requestId;
            });
        exporter
            .Setup(e => e.ProcessUserAsync(It.IsAny<UserRecord>(), It.IsAny<CancellationToken>()))
            .Callback<UserRecord, CancellationToken>(
                (record, _) => recordRequestIds.Add(record.GenerationRequestId)
            )
            .ReturnsAsync(1);
        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .Callback<BreweryRecord, CancellationToken>(
                (record, _) => recordRequestIds.Add(record.GenerationRequestId)
            )
            .ReturnsAsync(1);
        exporter
            .Setup(e => e.ProcessBeerAsync(It.IsAny<BeerRecord>(), It.IsAny<CancellationToken>()))
            .Callback<BeerRecord, CancellationToken>(
                (record, _) => recordRequestIds.Add(record.GenerationRequestId)
            )
            .ReturnsAsync(1);

        await Build(CuratedData(CityIn("Montréal")), exporter, OptionsFor(1))
            .RunAsync(TestContext.Current.CancellationToken);

        recordRequestIds.Should().HaveCountGreaterThan(2).And.Equal(requestIds);
        exporter.Verify(
            e =>
                e.FailGenerationRequestAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }

    [Fact]
    public async Task RunAsync_WhenAUserExportHitsADatabaseError_FailsTheRun()
    {
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e => e.ProcessUserAsync(It.IsAny<UserRecord>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TestDbException("connection lost"));

        await Assert.ThrowsAsync<TestDbException>(() =>
            Build(CuratedData(CityIn("Montréal")), exporter, OptionsFor(1))
                .RunAsync(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task RunAsync_WhenABreweryExportHitsADatabaseError_FailsTheRun()
    {
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(new TestDbException("connection lost"));

        await Assert.ThrowsAsync<TestDbException>(() =>
            Build(CuratedData(CityIn("Montréal")), exporter, OptionsFor(1))
                .RunAsync(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task RunAsync_WhenNoBreweryIsExported_GeneratesNoBeers()
    {
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(new InvalidOperationException("constraint violation"));
        PipelineOrchestrator orchestrator = Build(
            CuratedData(CityIn("Montréal")),
            exporter,
            OptionsFor(1)
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.BreweriesGenerated.Should().Be(0);
        result.BeersGenerated.Should().Be(0);
        exporter.Verify(
            e => e.ProcessBeerAsync(It.IsAny<BeerRecord>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task RunAsync_WithNoPersonas_Throws()
    {
        Mock<ICuratedDataService> curatedData = CuratedData(CityIn("Montréal"));
        curatedData.Setup(service => service.LoadPersonas()).Returns([]);

        PipelineOrchestrator orchestrator = Build(
            curatedData,
            new Mock<IExportService>(),
            OptionsFor(1)
        );

        await Assert.ThrowsAsync<InvalidDataException>(() =>
            orchestrator.RunAsync(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task RunAsync_WithNoPersonas_FailsTheUserBatchInsteadOfLeavingItRunning()
    {
        Mock<ICuratedDataService> curatedData = CuratedData(CityIn("Montréal"));
        curatedData.Setup(service => service.LoadPersonas()).Returns([]);

        Guid userBatchId = Guid.NewGuid();
        Mock<IExportService> exporter = new();
        exporter
            .Setup(e =>
                e.BeginGenerationBatchAsync(
                    "User",
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(userBatchId);

        PipelineOrchestrator orchestrator = Build(
            curatedData,
            exporter,
            OptionsFor(1, beersPerBrewery: 1)
        );

        await Assert.ThrowsAsync<InvalidDataException>(() =>
            orchestrator.RunAsync(TestContext.Current.CancellationToken)
        );

        exporter.Verify(
            e =>
                e.FailGenerationBatchAsync(
                    userBatchId,
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        exporter.Verify(
            e =>
                e.CompleteGenerationBatchAsync(
                    userBatchId,
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }

    [Fact]
    public async Task RunAsync_PlacesBreweriesWithinFiveKilometresOfTheCityCentre()
    {
        Mock<IExportService> exporter = new();
        List<BreweryRecord> captured = [];
        exporter
            .Setup(e =>
                e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
            )
            .Callback<BreweryRecord, CancellationToken>((r, _) => captured.Add(r))
            .ReturnsAsync(1);

        City[] cities = [.. Enumerable.Range(0, 30).Select(i => CityIn($"City{i}"))];
        PipelineOrchestrator orchestrator = Build(CuratedData(cities), exporter, OptionsFor(30));

        await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        captured
            .Should()
            .AllSatisfy(record =>
            {
                double distanceKm = Haversine(
                    record.Address.City.Latitude,
                    record.Address.City.Longitude,
                    record.Address.Latitude,
                    record.Address.Longitude
                );

                distanceKm.Should().BeLessThanOrEqualTo(5.001);
            });
    }

    [Fact]
    public async Task RunAsync_WithTheSameSeed_ProducesTheSameRun()
    {
        async Task<List<string>> RunOnce()
        {
            Mock<IExportService> exporter = new();
            List<string> names = [];
            exporter
                .Setup(e =>
                    e.ProcessBreweryAsync(It.IsAny<BreweryRecord>(), It.IsAny<CancellationToken>())
                )
                .Callback<BreweryRecord, CancellationToken>(
                    (r, _) => names.Add($"{r.Address.City.CityName}:{r.Address.Latitude:F6}")
                )
                .ReturnsAsync(1);

            City[] cities = [.. Enumerable.Range(0, 10).Select(i => CityIn($"City{i}"))];
            PipelineOrchestrator orchestrator = Build(
                CuratedData(cities),
                exporter,
                OptionsFor(5, 1234)
            );

            await orchestrator.RunAsync(TestContext.Current.CancellationToken);
            return names;
        }

        List<string> first = await RunOnce();
        List<string> second = await RunOnce();

        second.Should().Equal(first);
    }

    private static double Haversine(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadiusKm = 6371.0;

        double dLat = (lat2 - lat1) * Math.PI / 180.0;
        double dLon = (lon2 - lon1) * Math.PI / 180.0;

        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(lat1 * Math.PI / 180.0)
                * Math.Cos(lat2 * Math.PI / 180.0)
                * Math.Sin(dLon / 2)
                * Math.Sin(dLon / 2);

        return earthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}
