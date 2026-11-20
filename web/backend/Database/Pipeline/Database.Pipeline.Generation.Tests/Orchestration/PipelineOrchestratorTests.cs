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
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Moq;

namespace Biergarten.Pipeline.Tests.Orchestration;

public class PipelineOrchestratorTests
{
    private static City CityIn(string name, string iso3166_1 = "CA") =>
        new(
            CityName: name,
            StateProvince: "Quebec",
            Iso31662: "CA-QC",
            Country: "Canada",
            Iso31661: iso3166_1,
            Longitude: -73.5673,
            Latitude: 45.5017,
            LocalLanguages: ["fr"],
            PostalCode: PostalCodeSpec.Empty
        );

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
        mock.Setup(service => service.LoadBeerStyles()).Returns([]);

        return mock;
    }

    private static ApplicationOptions OptionsFor(int locationCount, int? seed = 7) =>
        new(
            new GeneratorOptions(GeneratorBackend.Mock, "mock", null, null, 1.0f, 0.95f),
            new PipelineOptions("prompts", locationCount, seed, Truncate: true)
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
        IUserAccountProvisioner? userAccountProvisioner = null
    ) =>
        new(
            curatedData.Object,
            enrichment ?? new MockEnrichmentService(),
            generator ?? new MockDataGenerator(),
            addresses ?? new MockAddressService(),
            exporter.Object,
            userAccountProvisioner ?? UserAccountProvisioner().Object,
            options,
            NullLogger<PipelineOrchestrator>.Instance,
            new FakeTimeProvider(new DateTimeOffset(2026, 11, 8, 0, 0, 0, TimeSpan.Zero))
        );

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
    public async Task RunAsync_WhenEnrichmentThrows_SkipsTheCityAndKeepsGoing()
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
            enrichment: enrichment.Object
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.CitiesEnriched.Should().Be(0);
        result.BreweriesGenerated.Should().Be(0);
        result.Skipped.Should().Be(2);

        exporter.Verify(e => e.FinalizeAsync(It.IsAny<CancellationToken>()), Times.Once);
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
            CuratedData(CityIn("Reykjavík", iso3166_1: "IS")),
            exporter,
            OptionsFor(1)
        );

        PipelineResult result = await orchestrator.RunAsync(TestContext.Current.CancellationToken);

        result.UsersGenerated.Should().Be(0);
        result.BreweriesGenerated.Should().Be(1);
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
        PipelineOrchestrator orchestrator = Build(curatedData, exporter, OptionsFor(1));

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
                e.BeginGenerationBatchAsync(
                    "User",
                    "mock",
                    "mock",
                    2,
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        exporter.Verify(
            e =>
                e.BeginGenerationBatchAsync(
                    "Brewery",
                    "mock",
                    "mock",
                    2,
                    It.IsAny<CancellationToken>()
                ),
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

        PipelineOrchestrator orchestrator = Build(curatedData, exporter, OptionsFor(1));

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
                OptionsFor(locationCount: 5, seed: 1234)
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
