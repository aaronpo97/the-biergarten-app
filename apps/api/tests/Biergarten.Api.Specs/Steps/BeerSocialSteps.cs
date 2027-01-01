using System.Data.Common;
using System.Net.Http.Json;
using System.Text.Json;
using AwesomeAssertions;
using Biergarten.Data;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

/// <summary>Steps for the ratings, comments and likes of beers.</summary>
/// <remarks>
///     <see cref="AuthSteps" /> sets the access token and <see cref="BeerSteps" /> sets the beer
///     post ID.
/// </remarks>
[Binding]
public class BeerSocialSteps(ScenarioContext scenario) : ApiStepsBase(scenario)
{
    private const string AccessTokenKey = "accessToken";
    private const string BeerPostIdKey = "beerPostId";

    private Guid BeerPostId => (Guid)Scenario[BeerPostIdKey];

    /// <summary>
    ///     Reads the ratings of the user who posted the beer, because that user also rates it.
    /// </summary>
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

    private void AssertFixtureStatus(int status, string operation) =>
        ((int)((HttpResponseMessage)Scenario[ResponseKey]).StatusCode)
            .Should()
            .Be(status, $"fixture {operation} must succeed");

    [Given("I rate the beer {int}")]
    public async Task GivenIRateTheBeer(int rating)
    {
        await SendRatingAsync(HttpMethod.Put, BeerPostId, rating);
        AssertFixtureStatus(204, "rating");
    }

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

    [Given("I have removed my rating of the beer")]
    public async Task GivenIHaveRemovedMyRatingOfTheBeer()
    {
        await SendRatingAsync(HttpMethod.Delete, BeerPostId);
        AssertFixtureStatus(204, "rating removal");
    }

    [When("I remove my rating of a non-existent beer")]
    public Task WhenIRemoveMyRatingOfANonExistentBeer() =>
        SendRatingAsync(HttpMethod.Delete, Guid.NewGuid());

    [When("an anonymous visitor removes a beer rating")]
    public Task WhenAnAnonymousVisitorRemovesABeerRating() =>
        SendRatingAsync(HttpMethod.Delete, Guid.NewGuid(), authenticated: false);

    [Given("my rating of the beer is {int} and starts in one hour")]
    public async Task GivenMyRatingStartsInOneHour(int rating)
    {
        // A future start makes the batch use the path for a close in the same millisecond.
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

    private async Task SendCommentAsync(Guid beerPostId, string comment, bool authenticated = true)
    {
        HttpRequestMessage request = new(HttpMethod.Post, $"/api/beer/{beerPostId}/comments");
        if (authenticated)
            request.Headers.Add("Authorization", $"Bearer {(string)Scenario[AccessTokenKey]}");
        request.Content = JsonContent.Create(new { comment });
        await SendAndStoreAsync(request);
    }

    private Task ListCommentsAsync(Guid beerPostId, string query = "") =>
        SendAndStoreAsync(new(HttpMethod.Get, $"/api/beer/{beerPostId}/comments{query}"));

    private JsonElement CommentPayload()
    {
        using JsonDocument document = JsonDocument.Parse((string)Scenario[ResponseBodyKey]);
        return document.RootElement.GetProperty("payload").Clone();
    }

    [Given("I comment {string} on the beer")]
    public async Task GivenICommentOnTheBeer(string comment)
    {
        await SendCommentAsync(BeerPostId, comment);
        ((int)((HttpResponseMessage)Scenario[ResponseKey]).StatusCode)
            .Should()
            .Be(201, "fixture comment creation must succeed");
    }

    [When("I comment {string} on the beer")]
    public Task WhenICommentOnTheBeer(string comment) => SendCommentAsync(BeerPostId, comment);

    [When("I comment {int} characters on the beer")]
    public Task WhenICommentCharactersOnTheBeer(int length) =>
        SendCommentAsync(BeerPostId, new string('a', length));

    [When("I comment {int} spaces on the beer")]
    public Task WhenICommentSpacesOnTheBeer(int length) =>
        SendCommentAsync(BeerPostId, new string(' ', length));

    [When("I comment on a non-existent beer")]
    public Task WhenICommentOnANonExistentBeer() => SendCommentAsync(Guid.NewGuid(), "Crisp.");

    [When("an anonymous visitor comments on a beer")]
    public Task WhenAnAnonymousVisitorCommentsOnABeer() =>
        SendCommentAsync(Guid.NewGuid(), "Crisp.", authenticated: false);

    [When("an anonymous visitor lists the comments of the beer")]
    public Task WhenAnAnonymousVisitorListsTheComments() => ListCommentsAsync(BeerPostId);

    [When("an anonymous visitor lists the comments of the beer with limit {int} and offset {int}")]
    public Task WhenAnAnonymousVisitorListsACommentPage(int limit, int offset) =>
        ListCommentsAsync(BeerPostId, $"?limit={limit}&offset={offset}");

    [When("an anonymous visitor lists the comments of a beer with limit {int} and offset {int}")]
    public Task WhenAnAnonymousVisitorListsACommentPageOfABeer(int limit, int offset) =>
        ListCommentsAsync(Guid.NewGuid(), $"?limit={limit}&offset={offset}");

    [When("an anonymous visitor lists the comments of a non-existent beer")]
    public Task WhenAnAnonymousVisitorListsTheCommentsOfANonExistentBeer() =>
        ListCommentsAsync(Guid.NewGuid());

    [Then("the created comment should be {string} by me")]
    public async Task ThenTheCreatedCommentShouldBeByMe(string comment)
    {
        JsonElement payload = CommentPayload();

        // The user who posted the beer also writes the comments.
        await using DbConnection connection = await OpenConnectionAsync();
        (Guid userId, string username) = await connection.QuerySingleAsync<(Guid, string)>(
            """
            SELECT ua.UserAccountID, ua.Username
            FROM Beer.BeerPost bp
            INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = bp.PostedByID
            WHERE bp.BeerPostID = @BeerPostId;
            """,
            new { BeerPostId }
        );

        payload.GetProperty("comment").GetString().Should().Be(comment);
        payload.GetProperty("commentedById").GetGuid().Should().Be(userId);
        payload.GetProperty("commentedByUsername").GetString().Should().Be(username);
        payload.GetProperty("commentId").GetGuid().Should().NotBeEmpty();
        payload.GetProperty("createdAt").GetDateTime().Should().NotBe(default);
        payload.GetProperty("updatedAt").ValueKind.Should().Be(JsonValueKind.Null);
    }

    [Then("the listed comments should be {string}")]
    public void ThenTheListedCommentsShouldBe(string comments)
    {
        CommentPayload()
            .EnumerateArray()
            .Select(item => item.GetProperty("comment").GetString())
            .Should()
            .Equal(comments.Split(", "));
    }

    private async Task SendLikeAsync(HttpMethod method, Guid beerPostId, bool authenticated = true)
    {
        HttpRequestMessage request = new(method, $"/api/beer/{beerPostId}/like");
        if (authenticated)
            request.Headers.Add("Authorization", $"Bearer {(string)Scenario[AccessTokenKey]}");
        await SendAndStoreAsync(request);
    }

    [Given("I like the beer")]
    public async Task GivenILikeTheBeer()
    {
        await SendLikeAsync(HttpMethod.Put, BeerPostId);
        AssertFixtureStatus(204, "like");
    }

    [When("I like the beer")]
    public Task WhenILikeTheBeer() => SendLikeAsync(HttpMethod.Put, BeerPostId);

    [Given("I have unliked the beer")]
    public async Task GivenIHaveUnlikedTheBeer()
    {
        await SendLikeAsync(HttpMethod.Delete, BeerPostId);
        AssertFixtureStatus(204, "unlike");
    }

    [When("I unlike the beer")]
    public Task WhenIUnlikeTheBeer() => SendLikeAsync(HttpMethod.Delete, BeerPostId);

    [When("I like a non-existent beer")]
    public Task WhenILikeANonExistentBeer() => SendLikeAsync(HttpMethod.Put, Guid.NewGuid());

    [When("I unlike a non-existent beer")]
    public Task WhenIUnlikeANonExistentBeer() => SendLikeAsync(HttpMethod.Delete, Guid.NewGuid());

    [When("an anonymous visitor likes a beer")]
    public Task WhenAnAnonymousVisitorLikesABeer() =>
        SendLikeAsync(HttpMethod.Put, Guid.NewGuid(), authenticated: false);

    [When("an anonymous visitor unlikes a beer")]
    public Task WhenAnAnonymousVisitorUnlikesABeer() =>
        SendLikeAsync(HttpMethod.Delete, Guid.NewGuid(), authenticated: false);

    [Given("my like of the beer starts in one hour")]
    public async Task GivenMyLikeStartsInOneHour()
    {
        // A future start makes the batch use the path for a close in the same millisecond.
        await using DbConnection connection = await OpenConnectionAsync();
        await connection.ExecuteAsync(
            """
            INSERT INTO Beer.BeerPostLike (BeerPostID, LikedByID, ValidFrom)
            SELECT bp.BeerPostID, bp.PostedByID, DATEADD(hour, 1, SYSUTCDATETIME())
            FROM Beer.BeerPost bp
            WHERE bp.BeerPostID = @BeerPostId;
            """,
            new { BeerPostId }
        );
    }

    /// <summary>
    ///     Reads the likes of the user who posted the beer, because that user also likes it.
    /// </summary>
    private async Task<List<LikeRow>> MyLikesAsync()
    {
        await using DbConnection connection = await OpenConnectionAsync();
        return (
            await connection.QueryAsync<LikeRow>(
                """
                SELECT l.ValidFrom, l.ValidTo
                FROM Beer.BeerPostLike l
                INNER JOIN Beer.BeerPost bp
                    ON bp.BeerPostID = l.BeerPostID AND bp.PostedByID = l.LikedByID
                WHERE l.BeerPostID = @BeerPostId;
                """,
                new { BeerPostId }
            )
        ).ToList();
    }

    private sealed record LikeRow(DateTime ValidFrom, DateTime? ValidTo);

    [Then("the beer should have {int} active and {int} closed likes from me")]
    public async Task ThenTheBeerShouldHaveLikesFromMe(int active, int closed)
    {
        List<LikeRow> rows = await MyLikesAsync();

        rows.Count(row => row.ValidTo is null).Should().Be(active);
        rows.Count(row => row.ValidTo is not null).Should().Be(closed);
    }

    [Then("my closed like of the beer should end {int} millisecond after it starts")]
    public async Task ThenMyClosedLikeShouldEndAfterItStarts(int milliseconds)
    {
        LikeRow closed = (await MyLikesAsync())
            .Should()
            .ContainSingle(row => row.ValidTo != null)
            .Subject;

        closed.ValidTo.Should().Be(closed.ValidFrom.AddMilliseconds(milliseconds));
    }

    [Then("every beer read should show me these values:")]
    public Task ThenEveryBeerReadShouldShowMe(Table table) =>
        AssertEveryBeerReadAsync(table, authenticated: true);

    [Then("every beer read should show an anonymous visitor these values:")]
    public Task ThenEveryBeerReadShouldShowAnAnonymousVisitor(Table table) =>
        AssertEveryBeerReadAsync(table, authenticated: false);

    [Then("the returned beer should show these values:")]
    public void ThenTheReturnedBeerShouldShow(Table table)
    {
        using JsonDocument document = JsonDocument.Parse((string)Scenario[ResponseBodyKey]);
        AssertBeerValues(document.RootElement.GetProperty("payload"), table);
    }

    private async Task AssertEveryBeerReadAsync(Table table, bool authenticated)
    {
        Guid breweryPostId = (Guid)Scenario["breweryPostId"];
        string[] urls =
        [
            $"/api/beer/{BeerPostId}",
            "/api/beer?limit=100",
            $"/api/brewery/{breweryPostId}/beers",
        ];

        foreach (string url in urls)
        {
            HttpRequestMessage request = new(HttpMethod.Get, url);
            if (authenticated)
                request.Headers.Add("Authorization", $"Bearer {(string)Scenario[AccessTokenKey]}");
            using JsonDocument document = JsonDocument.Parse(await SendAndStoreAsync(request));
            JsonElement payload = document.RootElement.GetProperty("payload");

            JsonElement beer =
                payload.ValueKind == JsonValueKind.Array
                    ? payload
                        .EnumerateArray()
                        .Single(item => item.GetProperty("beerPostId").GetGuid() == BeerPostId)
                    : payload;
            AssertBeerValues(beer, table);
        }
    }

    /// <summary>Compares JSON properties with a table.</summary>
    /// <remarks>The column name is the property name, and the cell is its JSON text.</remarks>
    private static void AssertBeerValues(JsonElement beer, Table table)
    {
        foreach (string property in table.Header)
            beer.GetProperty(property)
                .GetRawText()
                .Should()
                .Be(table.Rows[0][property], $"of {property}");
    }
}
