using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Repository;
using Biergarten.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Specs.Persistence;

/// <summary>
///     Groups the featured brewery tests in a collection that xUnit runs after the parallel tests.
/// </summary>
/// <remarks>
///     The cooldown tests read all brewery posts. A parallel scenario that adds a brewery
///     changes the test result.
/// </remarks>
[CollectionDefinition(nameof(FeaturedBreweryCollection), DisableParallelization = true)]
public sealed class FeaturedBreweryCollection;

/// <summary>
///     Tests the featured brewery write batches on the live database.
/// </summary>
/// <remarks>
///     Each test has its own day after the year 2200. Thus, a test does not use the rows of
///     other tests or of real featured days.
/// </remarks>
[Collection(nameof(FeaturedBreweryCollection))]
public sealed class FeaturedBreweryWriteBatchTests : IAsyncDisposable
{
    private readonly TestApiFactory _factory = new();
    private readonly IServiceScope _scope;
    private readonly DateTime _day = new DateTime(2200, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(
        Random.Shared.Next(0, 300_000)
    );

    public FeaturedBreweryWriteBatchTests() => _scope = _factory.Services.CreateScope();

    public async ValueTask DisposeAsync()
    {
        await using (SqlConnection connection = await OpenConnectionAsync())
        {
            await using SqlCommand command = connection.CreateCommand();
            command.CommandText = """
                DELETE FROM [Brewery].[FeaturedBrewery]
                WHERE [ValidFrom] >= DATEADD(day, -1000, @Day)
                    AND [ValidFrom] <= DATEADD(day, 1000, @Day)
                """;
            command.Parameters.AddWithValue("@Day", _day);
            await command.ExecuteNonQueryAsync();
        }

        _scope.Dispose();
        await _factory.DisposeAsync();
    }

    [Fact]
    public async Task FeatureRandomAsync_OnFreeDay_FeaturesPostOutsideCooldown()
    {
        IReadOnlyList<Guid> posts = await GetPostIdsAsync();
        posts.Should().HaveCountGreaterThan(1);
        // Only posts[0] stays out of the cooldown.
        for (int i = 1; i < posts.Count; i++)
            await FeatureManualAsync(posts[i], _day.AddDays(-i));

        FeaturedBrewerySelectionResult picked = await Repository()
            .FeatureRandomAsync(_day, posts.Count, TestContext.Current.CancellationToken);

        picked.Should().Be(FeaturedBrewerySelectionResult.Featured(posts[0]));
        (await GetStrategyAsync(_day)).Should().Be("Random");
    }

    [Fact]
    public async Task FeatureRandomAsync_EveryPostInCooldown_FallsBackToLeastRecentlyFeatured()
    {
        IReadOnlyList<Guid> posts = await GetPostIdsAsync();
        for (int i = 0; i < posts.Count; i++)
            await FeatureManualAsync(posts[i], _day.AddDays(-(i + 1)));

        FeaturedBrewerySelectionResult picked = await Repository()
            .FeatureRandomAsync(_day, posts.Count, TestContext.Current.CancellationToken);

        picked.Should().Be(FeaturedBrewerySelectionResult.Featured(posts[^1]));
    }

    [Fact]
    public async Task FeatureRandomAsync_OnFeaturedDay_InsertsNothingAndKeepsRow()
    {
        IReadOnlyList<Guid> posts = await GetPostIdsAsync();
        await FeatureManualAsync(posts[0], _day);

        FeaturedBrewerySelectionResult picked = await Repository()
            .FeatureRandomAsync(_day, 7, TestContext.Current.CancellationToken);

        picked.Outcome.Should().Be(FeaturedBrewerySelectionOutcome.DayAlreadyFeatured);
        (await GetStrategyAsync(_day)).Should().Be("Manual");
    }

    [Fact]
    public async Task FeatureManualAsync_OnFeaturedDay_ThrowsConflictException()
    {
        IReadOnlyList<Guid> posts = await GetPostIdsAsync();
        await FeatureManualAsync(posts[0], _day);

        Func<Task> act = () => FeatureManualAsync(posts[^1], _day);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task FeatureManualAsync_ForMissingBrewery_ThrowsNotFoundException()
    {
        Func<Task> act = () => FeatureManualAsync(Guid.NewGuid(), _day);

        await act.Should().ThrowAsync<NotFoundException>();
        (await GetStrategyAsync(_day)).Should().BeNull();
    }

    private IFeaturedBreweryRepository Repository() =>
        _scope.ServiceProvider.GetRequiredService<IFeaturedBreweryRepository>();

    private Task FeatureManualAsync(Guid breweryPostId, DateTime dayUtc) =>
        Repository()
            .FeatureManualAsync(breweryPostId, dayUtc, TestContext.Current.CancellationToken);

    private async Task<IReadOnlyList<Guid>> GetPostIdsAsync()
    {
        await using SqlConnection connection = await OpenConnectionAsync();
        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT [bp].[BreweryPostID]
            FROM [Brewery].[BreweryPost] [bp]
            ORDER BY [bp].[BreweryPostID]
            """;
        List<Guid> ids = [];
        await using SqlDataReader reader = await command.ExecuteReaderAsync(
            TestContext.Current.CancellationToken
        );
        while (await reader.ReadAsync(TestContext.Current.CancellationToken))
            ids.Add(reader.GetGuid(0));
        return ids;
    }

    private async Task<string?> GetStrategyAsync(DateTime dayUtc)
    {
        await using SqlConnection connection = await OpenConnectionAsync();
        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT [s].[Description]
            FROM [Brewery].[FeaturedBrewery] [fb]
            INNER JOIN [Brewery].[FeaturedBrewerySelectionStrategy] [s]
                ON [s].[FeaturedBrewerySelectionStrategyID] = [fb].[FeaturedBrewerySelectionStrategyID]
            WHERE [fb].[ValidFrom] = @Day
            """;
        command.Parameters.AddWithValue("@Day", dayUtc);
        return (string?)await command.ExecuteScalarAsync(TestContext.Current.CancellationToken);
    }

    private async Task<SqlConnection> OpenConnectionAsync()
    {
        SqlConnection connection = _factory
            .Services.GetRequiredService<ISqlConnectionFactory>()
            .CreateConnection();
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        return connection;
    }
}
