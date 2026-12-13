using System.Data.Common;
using System.Net.Http.Json;
using AwesomeAssertions;
using Biergarten.Data;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

[Binding]
public class BeerSocialSteps(ScenarioContext scenario) : ApiStepsBase(scenario)
{
    // Shared with BeerSteps and AuthSteps through the scenario context.
    private const string AccessTokenKey = "accessToken";
    private const string BeerPostIdKey = "beerPostId";

    private Guid BeerPostId => (Guid)Scenario[BeerPostIdKey];

    // The poster of the fixture beer is the user who rates it.
    private const string MyRatingsSql = """
        SELECT r.Rating, r.ValidFrom, r.ValidTo
        FROM Beer.BeerPostRating r
        INNER JOIN Beer.BeerPost bp
            ON bp.BeerPostID = r.BeerPostID AND bp.PostedByID = r.RatedByID
        WHERE r.BeerPostID = @BeerPostId
        ORDER BY r.ValidFrom;
        """;

    private sealed record RatingRow(int Rating, DateTime ValidFrom, DateTime? ValidTo);

    private async Task<DbConnection> OpenConnectionAsync()
    {
        DbConnection connection = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>()
            .CreateConnection();
        await connection.OpenAsync();
        return connection;
    }

    private async Task<List<RatingRow>> MyRatingsAsync()
    {
        await using DbConnection connection = await OpenConnectionAsync();
        return (await connection.QueryAsync<RatingRow>(MyRatingsSql, new { BeerPostId })).ToList();
    }

    private async Task SendRatingAsync(
        HttpMethod method,
        Guid beerPostId,
        int? rating = null,
        bool authenticated = true
    )
    {
        HttpRequestMessage request = new(method, $"/api/beer/{beerPostId}/rating");
        if (authenticated)
            request.Headers.Add("Authorization", $"Bearer {(string)Scenario[AccessTokenKey]}");
        if (rating is not null)
            request.Content = JsonContent.Create(new { rating });
        await SendAndStoreAsync(request);
    }

    [Given("I rate the beer {int}")]
    [When("I rate the beer {int}")]
    public Task WhenIRateTheBeer(int rating) => SendRatingAsync(HttpMethod.Put, BeerPostId, rating);

    [When("I rate a non-existent beer {int}")]
    public Task WhenIRateANonExistentBeer(int rating) =>
        SendRatingAsync(HttpMethod.Put, Guid.NewGuid(), rating);

    [When("an anonymous visitor rates a beer {int}")]
    public Task WhenAnAnonymousVisitorRatesABeer(int rating) =>
        SendRatingAsync(HttpMethod.Put, Guid.NewGuid(), rating, authenticated: false);

    [When("I remove my rating of the beer")]
    public Task WhenIRemoveMyRatingOfTheBeer() => SendRatingAsync(HttpMethod.Delete, BeerPostId);

    [When("I remove my rating of a non-existent beer")]
    public Task WhenIRemoveMyRatingOfANonExistentBeer() =>
        SendRatingAsync(HttpMethod.Delete, Guid.NewGuid());

    [When("an anonymous visitor removes a beer rating")]
    public Task WhenAnAnonymousVisitorRemovesABeerRating() =>
        SendRatingAsync(HttpMethod.Delete, Guid.NewGuid(), authenticated: false);

    [Given("my rating of the beer is {int} and starts in one hour")]
    public async Task GivenMyRatingStartsInOneHour(int rating)
    {
        // A start in the future makes the close take the same-millisecond path every time.
        await using DbConnection connection = await OpenConnectionAsync();
        await connection.ExecuteAsync(
            """
            INSERT INTO Beer.BeerPostRating (BeerPostID, RatedByID, Rating, ValidFrom)
            SELECT bp.BeerPostID, bp.PostedByID, @Rating, DATEADD(hour, 1, SYSUTCDATETIME())
            FROM Beer.BeerPost bp
            WHERE bp.BeerPostID = @BeerPostId;
            """,
            new { BeerPostId, Rating = rating }
        );
    }

    [Then("the beer should have these ratings from me:")]
    public async Task ThenTheBeerShouldHaveTheseRatingsFromMe(Table table)
    {
        List<RatingRow> rows = await MyRatingsAsync();

        rows.Select(row => (row.Rating, Active: row.ValidTo is null))
            .Should()
            .BeEquivalentTo(
                table.Rows.Select(row =>
                    (Rating: int.Parse(row["Rating"]), Active: bool.Parse(row["Active"]))
                )
            );
    }

    [Then("my closed rating of the beer should end {int} millisecond after it starts")]
    public async Task ThenMyClosedRatingShouldEndAfterItStarts(int milliseconds)
    {
        RatingRow closed = (await MyRatingsAsync())
            .Should()
            .ContainSingle(row => row.ValidTo != null)
            .Subject;

        closed.ValidTo.Should().Be(closed.ValidFrom.AddMilliseconds(milliseconds));
    }

    [Then("my active rating of the beer should start when my closed rating ends")]
    public async Task ThenMyActiveRatingShouldStartWhenMyClosedRatingEnds()
    {
        List<RatingRow> rows = await MyRatingsAsync();
        RatingRow closed = rows.Single(row => row.ValidTo is not null);
        RatingRow active = rows.Single(row => row.ValidTo is null);

        active.ValidFrom.Should().Be(closed.ValidTo!.Value);
    }
}
