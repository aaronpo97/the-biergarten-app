using System.Text.Json;
using AwesomeAssertions;
using Biergarten.Api.Features.Breweries.Repository;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

/// <summary>Steps for the featured brewery scenarios of issue #587.</summary>
/// <remarks>
///     Other scenarios can run at the same time. Each scenario gives the API a clock on its own
///     random day after the year 2200, thus no other scenario uses its featured record. The
///     fallback brewery post has a creation time in the year 9999, thus it stays the newest one.
/// </remarks>
[Binding]
public class FeaturedBrewerySteps(ScenarioContext scenario) : ApiStepsBase(scenario)
{
    private readonly DateTime _today = new DateTime(2200, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(
        Random.Shared.Next(0, 300_000)
    );
    private Guid? _chosen;
    private Guid? _fallback;

    /// <summary>
    ///     The day of the window that this scenario added, or <see langword="null" />.
    /// </summary>
    /// <remarks>Thus, the cleanup does not remove the windows of other scenarios.</remarks>
    private DateTime? _windowDay;
    private (DateTime ValidFrom, DateTime ValidTo) _windowBounds;

    /// <summary>
    ///     Sets the clock before the Background step, because that step builds the host.
    /// </summary>
    [BeforeScenario]
    [Scope(Feature = "Featured Brewery")]
    public void UseAClockOnTheScenarioDay() =>
        Scenario[FactoryKey] = new TestApiFactory(
            new FakeTimeProvider(new DateTimeOffset(_today.AddHours(12)))
        );

    [Given("a chosen brewery and a newer fallback brewery")]
    public async Task GivenAChosenBreweryAndAFallbackBrewery()
    {
        _chosen = await CreateBreweryAsync(createdAt: DateTime.UtcNow);
        _fallback = await CreateBreweryAsync(
            createdAt: new DateTime(9999, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        );
    }

    [Given("the chosen brewery is featured today")]
    public Task GivenTheChosenBreweryIsFeaturedToday() => FeatureChosenAsync(_today);

    [Given("the chosen brewery was featured on a past day")]
    public Task GivenTheChosenBreweryWasFeaturedOnAPastDay() =>
        FeatureChosenAsync(_today.AddDays(-1));

    [Given("no brewery is featured today")]
    public async Task GivenNoBreweryIsFeaturedToday()
    {
        await using SqlConnection connection = await OpenConnectionAsync();
        int windows = await connection.QuerySingleAsync<int>(
            "SELECT COUNT(*) FROM [Brewery].[FeaturedBrewery] WHERE [ValidFrom] = @Day",
            new { Day = _today }
        );

        windows.Should().Be(0);
    }

    [When("the chosen brewery is deleted")]
    public async Task WhenTheChosenBreweryIsDeleted()
    {
        await using SqlConnection connection = await OpenConnectionAsync();
        await connection.ExecuteAsync(
            "DELETE FROM [Brewery].[BreweryPost] WHERE [BreweryPostID] = @Chosen",
            new { Chosen = _chosen }
        );
    }

    [When("a client calls GET {string}")]
    public async Task WhenAClientCallsGet(string url)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, url);
        await SendAndStoreAsync(request);
    }

    [Then("the response contains the chosen brewery")]
    public void ThenTheResponseContainsTheChosenBrewery() => AssertResponseBrewery(_chosen!.Value);

    [Then("the response contains the fallback brewery")]
    public void ThenTheResponseContainsTheFallbackBrewery() =>
        AssertResponseBrewery(_fallback!.Value);

    [Then("the featured record stays with no brewery")]
    public async Task ThenTheFeaturedRecordStaysWithNoBrewery()
    {
        await using SqlConnection connection = await OpenConnectionAsync();
        Guid? breweryPostId = await connection.QuerySingleAsync<Guid?>(
            "SELECT [BreweryPostID] FROM [Brewery].[FeaturedBrewery] WHERE [ValidFrom] = @Day",
            new { Day = _windowDay }
        );

        breweryPostId.Should().BeNull();
    }

    [Then("the featured record keeps its start and end times")]
    public async Task ThenTheFeaturedRecordKeepsItsTimes() =>
        (await ReadWindowBoundsAsync()).Should().Be(_windowBounds);

    [AfterScenario]
    public async Task DeleteFeaturedBreweryFixtures()
    {
        if (_chosen is null)
            return;

        await using SqlConnection connection = await OpenConnectionAsync();
        await connection.ExecuteAsync(
            """
            DELETE FROM [Brewery].[FeaturedBrewery] WHERE [ValidFrom] = @Day;
            DELETE FROM [Brewery].[BreweryPost] WHERE [BreweryPostID] IN (@Chosen, @Fallback);
            """,
            new
            {
                Day = _windowDay,
                Chosen = _chosen,
                Fallback = _fallback,
            }
        );
    }

    private async Task FeatureChosenAsync(DateTime dayUtc)
    {
        using IServiceScope scope = GetFactory().Services.CreateScope();
        await scope
            .ServiceProvider.GetRequiredService<IFeaturedBreweryRepository>()
            .FeatureManualAsync(_chosen!.Value, dayUtc);
        _windowDay = dayUtc;
        _windowBounds = await ReadWindowBoundsAsync();
    }

    private async Task<(DateTime ValidFrom, DateTime ValidTo)> ReadWindowBoundsAsync()
    {
        await using SqlConnection connection = await OpenConnectionAsync();
        return await connection.QuerySingleAsync<(DateTime, DateTime)>(
            "SELECT [ValidFrom], [ValidTo] FROM [Brewery].[FeaturedBrewery] WHERE [ValidFrom] = @Day",
            new { Day = _windowDay }
        );
    }

    private void AssertResponseBrewery(Guid expected)
    {
        using JsonDocument response = JsonDocument.Parse((string)Scenario[ResponseBodyKey]);
        response
            .RootElement.GetProperty("payload")
            .GetProperty("breweryPostId")
            .GetGuid()
            .Should()
            .Be(expected);
    }

    private async Task<Guid> CreateBreweryAsync(DateTime createdAt)
    {
        await using SqlConnection connection = await OpenConnectionAsync();
        return await connection.QuerySingleAsync<Guid>(
            """
            INSERT INTO [Brewery].[BreweryPost]
                ([BreweryName], [Description], [PostedByID], [CreatedAt])
            OUTPUT [inserted].[BreweryPostID]
            SELECT TOP (1)
                N'Featured Spec Brewery', N'A fixture brewery.', [UserAccountID],
                @CreatedAt
            FROM [Auth].[UserAccount];
            """,
            new { CreatedAt = createdAt }
        );
    }

    private async Task<SqlConnection> OpenConnectionAsync()
    {
        SqlConnection connection = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>()
            .CreateConnection();
        await connection.OpenAsync();
        return connection;
    }
}
