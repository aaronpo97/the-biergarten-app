using System.Data.Common;
using System.Net.Http.Json;
using System.Text.Json;
using AwesomeAssertions;
using Biergarten.Data;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

[Binding]
public class BeerSteps(ScenarioContext scenario) : ApiStepsBase(scenario)
{
    // Shared with BrewerySteps and AuthSteps through the scenario context.
    private const string AccessTokenKey = "accessToken";
    private const string CityIdKey = "cityId";
    private const string BreweryPostIdKey = "breweryPostId";

    private const string BeerStyleIdKey = "beerStyleId";
    private const string BeerPostIdKey = "beerPostId";
    private const string BeerRowVersionKey = "beerRowVersion";

    private const string FixtureBeerStyleName = "Fixture Style";

    private HttpRequestMessage NewRequest(HttpMethod method, string url, bool authenticated)
    {
        HttpRequestMessage requestMessage = new(method, url);
        if (authenticated && Scenario.TryGetValue<string>(AccessTokenKey, out string? accessToken))
            requestMessage.Headers.Add("Authorization", $"Bearer {accessToken}");
        return requestMessage;
    }

    private async Task SendAsync(HttpRequestMessage requestMessage)
    {
        HttpResponseMessage response = await GetClient().SendAsync(requestMessage);
        Scenario[ResponseKey] = response;
        Scenario[ResponseBodyKey] = await response.Content.ReadAsStringAsync();
    }

    private Guid Required(string key) =>
        Scenario.TryGetValue(key, out Guid id)
            ? id
            : throw new InvalidOperationException($"{key} not found in scenario");

    private JsonElement ResponsePayload()
    {
        Scenario.TryGetValue<string>(ResponseBodyKey, out string? body).Should().BeTrue();
        using JsonDocument doc = JsonDocument.Parse(body!);
        return doc.RootElement.GetProperty("payload").Clone();
    }

    private async Task CreateBeerAsync(
        string name,
        string description,
        decimal abv,
        int ibu,
        Guid breweryPostId,
        Guid beerStyleId
    )
    {
        HttpRequestMessage requestMessage = NewRequest(HttpMethod.Post, "/api/beer", true);
        requestMessage.Content = JsonContent.Create(
            new
            {
                name,
                description,
                abv,
                ibu,
                breweryPostId,
                beerStyleId,
            }
        );
        await SendAsync(requestMessage);
    }

    [Given("a beer style exists")]
    public async Task GivenABeerStyleExists()
    {
        ISqlConnectionFactory connectionFactory = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>();
        await using DbConnection connection = connectionFactory.CreateConnection();
        await connection.OpenAsync();

        Scenario[BeerStyleIdKey] = await connection.ExecuteScalarAsync<Guid>(
            """
            IF NOT EXISTS (SELECT 1 FROM Beer.BeerStyle WHERE StyleName = @StyleName)
                INSERT INTO Beer.BeerStyle (StyleName, Description)
                VALUES (@StyleName, N'A beer style for the integration tests.');

            SELECT BeerStyleID FROM Beer.BeerStyle WHERE StyleName = @StyleName;
            """,
            new { StyleName = FixtureBeerStyleName }
        );
    }

    [When("I create a beer with values:")]
    public async Task WhenICreateABeerWithValues(Table table)
    {
        DataTableRow row = table.Rows[0];
        await CreateBeerAsync(
            row["Name"] ?? "",
            row["Description"] ?? "",
            decimal.Parse(row["Abv"], System.Globalization.CultureInfo.InvariantCulture),
            int.Parse(row["Ibu"]),
            Required(BreweryPostIdKey),
            Required(BeerStyleIdKey)
        );
    }

    [When("I create a beer for a non-existent brewery")]
    public async Task WhenICreateABeerForANonExistentBrewery()
    {
        await CreateBeerAsync(
            "Ghost Beer",
            "A beer from a brewery that does not exist",
            5m,
            20,
            Guid.NewGuid(),
            Required(BeerStyleIdKey)
        );
    }

    [When("I create a beer with a non-existent beer style")]
    public async Task WhenICreateABeerWithANonExistentBeerStyle()
    {
        await CreateBeerAsync(
            "Styleless Beer",
            "A beer with a style that does not exist",
            5m,
            20,
            Required(BreweryPostIdKey),
            Guid.NewGuid()
        );
    }

    [Given("I have created a beer")]
    public async Task GivenIHaveCreatedABeer()
    {
        await CreateBeerAsync(
            "Test Beer",
            "A test beer",
            5.2m,
            30,
            Required(BreweryPostIdKey),
            Required(BeerStyleIdKey)
        );

        Scenario
            .TryGetValue<HttpResponseMessage>(ResponseKey, out HttpResponseMessage? response)
            .Should()
            .BeTrue();
        ((int)response!.StatusCode).Should().Be(201, "fixture beer creation must succeed");

        JsonElement payload = ResponsePayload();
        Scenario[BeerPostIdKey] = payload.GetProperty("beerPostId").GetGuid();
        Scenario[BeerRowVersionKey] =
            payload.GetProperty("rowVersion").GetString()
            ?? throw new InvalidOperationException("rowVersion missing from created beer");
    }

    [Given("another brewery has a beer")]
    public async Task GivenAnotherBreweryHasABeer()
    {
        HttpRequestMessage breweryRequest = NewRequest(HttpMethod.Post, "/api/brewery", true);
        breweryRequest.Content = JsonContent.Create(
            new
            {
                breweryName = "Other Brewery",
                description = "A second brewery",
                location = new
                {
                    cityId = Required(CityIdKey),
                    addressLine1 = "1 Other St",
                    addressLine2 = (string?)null,
                    postalCode = "00000",
                    coordinates = (object?)null,
                },
            }
        );
        await SendAsync(breweryRequest);
        Guid otherBreweryId = ResponsePayload().GetProperty("breweryPostId").GetGuid();

        await CreateBeerAsync(
            "Other Beer",
            "A beer from the other brewery",
            6m,
            40,
            otherBreweryId,
            Required(BeerStyleIdKey)
        );
        ((int)((HttpResponseMessage)Scenario[ResponseKey]).StatusCode)
            .Should()
            .Be(201, "fixture beer creation must succeed");
    }

    [When("an anonymous visitor retrieves the beer by ID")]
    public async Task WhenAnAnonymousVisitorRetrievesTheBeerById()
    {
        await SendAsync(NewRequest(HttpMethod.Get, $"/api/beer/{Required(BeerPostIdKey)}", false));
    }

    [When("an anonymous visitor retrieves a beer by a non-existent ID")]
    public async Task WhenAnAnonymousVisitorRetrievesABeerByANonExistentId()
    {
        await SendAsync(NewRequest(HttpMethod.Get, $"/api/beer/{Guid.NewGuid()}", false));
    }

    [When("an anonymous visitor lists the beers of the brewery")]
    public async Task WhenAnAnonymousVisitorListsTheBeersOfTheBrewery()
    {
        await SendAsync(
            NewRequest(HttpMethod.Get, $"/api/brewery/{Required(BreweryPostIdKey)}/beers", false)
        );
    }

    [When("an anonymous visitor lists the beers of a non-existent brewery")]
    public async Task WhenAnAnonymousVisitorListsTheBeersOfANonExistentBrewery()
    {
        await SendAsync(NewRequest(HttpMethod.Get, $"/api/brewery/{Guid.NewGuid()}/beers", false));
    }

    [Then("every listed beer belongs to the brewery")]
    public void ThenEveryListedBeerBelongsToTheBrewery()
    {
        Guid breweryPostId = Required(BreweryPostIdKey);
        JsonElement payload = ResponsePayload();

        payload.GetArrayLength().Should().BeGreaterThan(0);
        foreach (JsonElement beer in payload.EnumerateArray())
            beer.GetProperty("brewery")
                .GetProperty("breweryPostId")
                .GetGuid()
                .Should()
                .Be(breweryPostId);
    }

    [Then("the listed beers include the created beer")]
    public void ThenTheListedBeersIncludeTheCreatedBeer()
    {
        Guid beerPostId = Required(BeerPostIdKey);

        ResponsePayload()
            .EnumerateArray()
            .Select(beer => beer.GetProperty("beerPostId").GetGuid())
            .Should()
            .Contain(beerPostId);
    }

    [When("an anonymous visitor lists the beer styles")]
    public async Task WhenAnAnonymousVisitorListsTheBeerStyles()
    {
        await SendAsync(NewRequest(HttpMethod.Get, "/api/beer-style", false));
    }

    [Then("the listed beer styles include the fixture style")]
    public void ThenTheListedBeerStylesIncludeTheFixtureStyle()
    {
        ResponsePayload()
            .EnumerateArray()
            .Select(style => style.GetProperty("styleName").GetString())
            .Should()
            .Contain(FixtureBeerStyleName);
    }

    private async Task UpdateBeerAsync(
        Guid routeId,
        Guid payloadId,
        string name,
        string description,
        decimal abv,
        int ibu,
        Guid? beerStyleId = null,
        string? rowVersion = null,
        bool authenticated = true
    )
    {
        HttpRequestMessage requestMessage = NewRequest(
            HttpMethod.Put,
            $"/api/beer/{routeId}",
            authenticated
        );
        requestMessage.Content = JsonContent.Create(
            new
            {
                beerPostId = payloadId,
                rowVersion = rowVersion ?? (string)Scenario[BeerRowVersionKey],
                name,
                description,
                abv,
                ibu,
                beerStyleId = beerStyleId ?? Required(BeerStyleIdKey),
            }
        );
        await SendAsync(requestMessage);
    }

    [When("I update the beer with values:")]
    public async Task WhenIUpdateTheBeerWithValues(Table table)
    {
        DataTableRow row = table.Rows[0];
        Guid beerPostId = Required(BeerPostIdKey);
        await UpdateBeerAsync(
            beerPostId,
            beerPostId,
            row["Name"] ?? "",
            row["Description"] ?? "",
            decimal.Parse(row["Abv"], System.Globalization.CultureInfo.InvariantCulture),
            int.Parse(row["Ibu"])
        );
    }

    [Given("I have updated the beer once")]
    public async Task GivenIHaveUpdatedTheBeerOnce()
    {
        Guid beerPostId = Required(BeerPostIdKey);
        await UpdateBeerAsync(beerPostId, beerPostId, "First Write", "First details", 5m, 20);
        ((int)((HttpResponseMessage)Scenario[ResponseKey]).StatusCode)
            .Should()
            .Be(200, "the first update must succeed");
    }

    [When("I update the beer with a mismatched ID")]
    public async Task WhenIUpdateTheBeerWithAMismatchedId()
    {
        await UpdateBeerAsync(
            Required(BeerPostIdKey),
            Guid.NewGuid(),
            "Mismatch",
            "Mismatch",
            5m,
            20
        );
    }

    [When("an anonymous visitor updates a beer")]
    public async Task WhenAnAnonymousVisitorUpdatesABeer()
    {
        Guid beerPostId = Guid.NewGuid();
        await UpdateBeerAsync(
            beerPostId,
            beerPostId,
            "Anonymous Edit",
            "Anonymous Edit",
            5m,
            20,
            Guid.NewGuid(),
            Convert.ToBase64String([0x00, 0x00, 0x00, 0x00]),
            authenticated: false
        );
    }

    [When("I update a non-existent beer")]
    public async Task WhenIUpdateANonExistentBeer()
    {
        Guid beerPostId = Guid.NewGuid();
        await UpdateBeerAsync(
            beerPostId,
            beerPostId,
            "Ghost Beer",
            "A beer that does not exist",
            5m,
            20,
            rowVersion: Convert.ToBase64String([0x00, 0x00, 0x00, 0x00])
        );
    }

    [When("I update the beer with a non-existent beer style")]
    public async Task WhenIUpdateTheBeerWithANonExistentBeerStyle()
    {
        Guid beerPostId = Required(BeerPostIdKey);
        await UpdateBeerAsync(
            beerPostId,
            beerPostId,
            "Styleless Beer",
            "A beer with a style that does not exist",
            5m,
            20,
            Guid.NewGuid()
        );
    }

    [When("I delete the beer")]
    public async Task WhenIDeleteTheBeer()
    {
        await SendAsync(
            NewRequest(HttpMethod.Delete, $"/api/beer/{Required(BeerPostIdKey)}", true)
        );
    }

    [When("I delete a non-existent beer")]
    public async Task WhenIDeleteANonExistentBeer()
    {
        await SendAsync(NewRequest(HttpMethod.Delete, $"/api/beer/{Guid.NewGuid()}", true));
    }

    [Then("retrieving the beer by ID should now return HTTP status {int}")]
    public async Task ThenRetrievingTheBeerByIdShouldNowReturnHttpStatus(int expectedStatus)
    {
        HttpResponseMessage response = await GetClient()
            .GetAsync($"/api/beer/{Required(BeerPostIdKey)}");
        ((int)response.StatusCode).Should().Be(expectedStatus);
    }

    [Given("the beer has a comment")]
    public async Task GivenTheBeerHasAComment()
    {
        // No endpoint writes beer comments yet, so the fixture inserts one directly.
        ISqlConnectionFactory connectionFactory = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>();
        await using DbConnection connection = connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await connection.ExecuteAsync(
            """
            INSERT INTO Beer.BeerPostComment (Comment, BeerPostID, CommentedByID, Rating)
            SELECT N'A fixture comment.', bp.BeerPostID, bp.PostedByID, 4
            FROM Beer.BeerPost bp
            WHERE bp.BeerPostID = @BeerPostId;
            """,
            new { BeerPostId = Required(BeerPostIdKey) }
        );
    }
}
