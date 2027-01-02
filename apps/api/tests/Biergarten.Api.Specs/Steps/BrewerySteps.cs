using System.Data.Common;
using System.Text;
using System.Text.Json;
using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Repository;
using Biergarten.Data;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

[Binding]
public class BrewerySteps(ScenarioContext scenario) : ApiStepsBase(scenario)
{
    private const string AccessTokenKey = "accessToken";
    private const string CityIdKey = "cityId";
    private const string BreweryPostIdKey = "breweryPostId";
    private const string BreweryRowVersionKey = "breweryRowVersion";

    private const string FixtureCountryName = "Fixture Country";
    private const string FixtureCountryIsoCode = "FX";
    private const string FixtureStateProvinceName = "Fixture State";
    private const string FixtureStateProvinceIsoCode = "FX-TS";
    private const string FixtureCityName = "Fixture City";

    private HttpRequestMessage NewAuthenticatedRequest(HttpMethod method, string url)
    {
        HttpRequestMessage requestMessage = new(method, url);
        if (Scenario.TryGetValue<string>(AccessTokenKey, out string? accessToken))
            requestMessage.Headers.Add("Authorization", $"Bearer {accessToken}");
        return requestMessage;
    }

    private async Task SendAsync(HttpRequestMessage requestMessage)
    {
        HttpClient client = GetClient();
        HttpResponseMessage response = await client.SendAsync(requestMessage);
        string responseBody = await response.Content.ReadAsStringAsync();

        Scenario[ResponseKey] = response;
        Scenario[ResponseBodyKey] = responseBody;
    }

    [Given("a city exists")]
    public async Task GivenACityExists()
    {
        ISqlConnectionFactory connectionFactory = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>();
        LocationRepository repository = new(connectionFactory);

        int countryId =
            await repository.GetCountryIdAsync(FixtureCountryIsoCode)
            ?? await repository.CreateCountryAsync(FixtureCountryName, FixtureCountryIsoCode);

        int stateProvinceId =
            await repository.GetStateProvinceIdAsync(FixtureStateProvinceIsoCode)
            ?? await repository.CreateStateProvinceAsync(
                FixtureStateProvinceName,
                FixtureStateProvinceIsoCode,
                countryId
            );

        Guid cityId =
            await repository.GetCityIdAsync(FixtureCityName, FixtureStateProvinceIsoCode)
            ?? await repository.CreateCityAsync(FixtureCityName, stateProvinceId);

        Scenario[CityIdKey] = cityId;
    }

    private async Task CreateBreweryAsync(
        string breweryName,
        string description,
        string addressLine1,
        string postalCode,
        Guid cityId,
        short? foundedYear = null,
        int? breweryTypeId = null,
        string? website = null
    )
    {
        var createData = new
        {
            breweryName,
            description,
            foundedYear,
            breweryTypeId,
            website,
            location = new
            {
                cityId,
                addressLine1,
                addressLine2 = (string?)null,
                postalCode,
                coordinates = (object?)null,
            },
        };

        HttpRequestMessage requestMessage = NewAuthenticatedRequest(
            HttpMethod.Post,
            "/api/brewery"
        );
        requestMessage.Content = new StringContent(
            JsonSerializer.Serialize(createData),
            Encoding.UTF8,
            "application/json"
        );

        await SendAsync(requestMessage);
    }

    [When("I create a brewery with values:")]
    public async Task WhenICreateABreweryWithValues(Table table)
    {
        DataTableRow row = table.Rows[0];
        Guid cityId = Scenario.TryGetValue(CityIdKey, out Guid id) ? id : Guid.NewGuid();

        await CreateBreweryAsync(
            row["BreweryName"] ?? "",
            row["Description"] ?? "",
            row["AddressLine1"] ?? "",
            row["PostalCode"] ?? "",
            cityId
        );
    }

    [When("I create a brewery with a non-existent city")]
    public async Task WhenICreateABreweryWithANonExistentCity()
    {
        await CreateBreweryAsync(
            "Ghost City Brewery",
            "A brewery in a city that does not exist",
            "1 Nowhere St",
            "00000",
            Guid.NewGuid()
        );
    }

    [When("I create a brewery with year {int}, type {string} and website {string}")]
    public async Task WhenICreateABreweryWithDetails(
        int foundedYear,
        string breweryType,
        string website
    )
    {
        await CreateBreweryAsync(
            "Detailed Brewery",
            "A brewery with details",
            "1 Detail St",
            "00000",
            (Guid)Scenario[CityIdKey],
            (short)foundedYear,
            await GetBreweryTypeIdAsync(breweryType),
            website
        );
    }

    [Given("I have created a brewery")]
    public async Task GivenIHaveCreatedABrewery()
    {
        Guid cityId = Scenario.TryGetValue(CityIdKey, out Guid id)
            ? id
            : throw new InvalidOperationException("city ID not found in scenario");

        await CreateBreweryAsync("Test Brewery", "A test brewery", "123 Test St", "00000", cityId);

        Scenario
            .TryGetValue<HttpResponseMessage>(ResponseKey, out HttpResponseMessage? response)
            .Should()
            .BeTrue();
        ((int)response!.StatusCode).Should().Be(201, "fixture brewery creation must succeed");

        Scenario.TryGetValue<string>(ResponseBodyKey, out string? responseBody).Should().BeTrue();
        using JsonDocument doc = JsonDocument.Parse(responseBody!);
        JsonElement payload = doc.RootElement.GetProperty("payload");

        Scenario[BreweryPostIdKey] = payload.GetProperty("breweryPostId").GetGuid();
        Scenario[BreweryRowVersionKey] =
            payload.GetProperty("rowVersion").GetString()
            ?? throw new InvalidOperationException("rowVersion missing from created brewery");
    }

    private Guid GetCreatedBreweryPostId()
    {
        return Scenario.TryGetValue(BreweryPostIdKey, out Guid id)
            ? id
            : throw new InvalidOperationException("brewery post ID not found in scenario");
    }

    [When("I set the brewery details to year {int}, type {string} and website {string}")]
    public async Task WhenISetTheBreweryDetails(int foundedYear, string breweryType, string website)
    {
        await UpdateBreweryAsync(
            "Test Brewery",
            "A test brewery",
            null,
            (short)foundedYear,
            await GetBreweryTypeIdAsync(breweryType),
            website
        );
    }

    [When("I clear the brewery details")]
    public async Task WhenIClearTheBreweryDetails()
    {
        JsonElement payload = await GetBreweryPayloadAsync();
        Scenario[BreweryRowVersionKey] = payload.GetProperty("rowVersion").GetString()!;
        await UpdateBreweryAsync("Test Brewery", "A test brewery", null);
    }

    [Then(
        "retrieving the brewery by ID should show year {int}, type {string} and website {string}"
    )]
    public async Task ThenRetrievingTheBreweryShouldShowDetails(
        int foundedYear,
        string breweryType,
        string website
    )
    {
        JsonElement payload = await GetBreweryPayloadAsync();
        payload.GetProperty("foundedYear").GetInt32().Should().Be(foundedYear);
        payload.GetProperty("breweryType").GetString().Should().Be(breweryType);
        payload.GetProperty("website").GetString().Should().Be(website);
    }

    [Then("retrieving the brewery by ID should show no brewery details")]
    public async Task ThenRetrievingTheBreweryShouldShowNoDetails()
    {
        JsonElement payload = await GetBreweryPayloadAsync();
        payload.GetProperty("foundedYear").ValueKind.Should().Be(JsonValueKind.Null);
        payload.GetProperty("breweryType").ValueKind.Should().Be(JsonValueKind.Null);
        payload.GetProperty("website").ValueKind.Should().Be(JsonValueKind.Null);
    }

    /// <summary>Returns the ID of a brewery type.</summary>
    /// <remarks>If there is no match, the method returns an ID that no type has.</remarks>
    private async Task<int> GetBreweryTypeIdAsync(string description)
    {
        await SendAsync(new HttpRequestMessage(HttpMethod.Get, "/api/brewery-type"));
        using JsonDocument body = JsonDocument.Parse((string)Scenario[ResponseBodyKey]);
        foreach (JsonElement type in body.RootElement.GetProperty("payload").EnumerateArray())
        {
            if (type.GetProperty("description").GetString() == description)
                return type.GetProperty("breweryTypeId").GetInt32();
        }

        return int.MaxValue;
    }

    [When("I list the brewery types")]
    public async Task WhenIListTheBreweryTypes()
    {
        await SendAsync(new HttpRequestMessage(HttpMethod.Get, "/api/brewery-type"));
    }

    [Then("the listed brewery types include {string}")]
    public void ThenTheListedBreweryTypesInclude(string description)
    {
        using JsonDocument body = JsonDocument.Parse((string)Scenario[ResponseBodyKey]);
        body.RootElement.GetProperty("payload")
            .EnumerateArray()
            .Select(type => type.GetProperty("description").GetString())
            .Should()
            .Contain(description);
    }

    [When("I retrieve the brewery by ID")]
    public async Task WhenIRetrieveTheBreweryById()
    {
        HttpRequestMessage requestMessage = NewAuthenticatedRequest(
            HttpMethod.Get,
            $"/api/brewery/{GetCreatedBreweryPostId()}"
        );
        await SendAsync(requestMessage);
    }

    [When("I request the brewery count")]
    public async Task WhenIRequestTheBreweryCount()
    {
        await SendAsync(new HttpRequestMessage(HttpMethod.Get, "/api/brewery/count"));
    }

    [Then("the response payload should be a number of at least {int}")]
    public void ThenTheResponsePayloadShouldBeANumberOfAtLeast(int minimum)
    {
        Scenario.TryGetValue(ResponseBodyKey, out string? responseBody).Should().BeTrue();

        using JsonDocument doc = JsonDocument.Parse(responseBody!);
        doc.RootElement.TryGetProperty("payload", out JsonElement payload).Should().BeTrue();
        payload.ValueKind.Should().Be(JsonValueKind.Number);
        payload.GetInt32().Should().BeGreaterThanOrEqualTo(minimum);
    }

    [When("I retrieve a brewery by a non-existent ID")]
    public async Task WhenIRetrieveABreweryByANonExistentId()
    {
        HttpRequestMessage requestMessage = NewAuthenticatedRequest(
            HttpMethod.Get,
            $"/api/brewery/{Guid.NewGuid()}"
        );
        await SendAsync(requestMessage);
    }

    private async Task UpdateBreweryAsync(
        string breweryName,
        string description,
        object? location,
        short? foundedYear = null,
        int? breweryTypeId = null,
        string? website = null
    )
    {
        Guid breweryPostId = GetCreatedBreweryPostId();
        string rowVersion = Scenario.TryGetValue<string>(BreweryRowVersionKey, out string? rv)
            ? rv
            : throw new InvalidOperationException("row version not found in scenario");

        var updateData = new
        {
            breweryPostId,
            rowVersion,
            breweryName,
            description,
            location,
            foundedYear,
            breweryTypeId,
            website,
        };

        HttpRequestMessage requestMessage = NewAuthenticatedRequest(
            HttpMethod.Put,
            $"/api/brewery/{breweryPostId}"
        );
        requestMessage.Content = new StringContent(
            JsonSerializer.Serialize(updateData),
            Encoding.UTF8,
            "application/json"
        );

        await SendAsync(requestMessage);
    }

    [When("I update the brewery with values:")]
    public async Task WhenIUpdateTheBreweryWithValues(Table table)
    {
        DataTableRow row = table.Rows[0];
        await UpdateBreweryAsync(row["BreweryName"] ?? "", row["Description"] ?? "", null);
    }

    [Given("I have updated the brewery once")]
    public async Task GivenIHaveUpdatedTheBreweryOnce()
    {
        await UpdateBreweryAsync("First Write", "First details", null);
        ((int)((HttpResponseMessage)Scenario[ResponseKey]).StatusCode)
            .Should()
            .Be(200, "the first update must succeed");
    }

    [When("I update the brewery with a non-existent city")]
    public async Task WhenIUpdateTheBreweryWithANonExistentCity()
    {
        await UpdateBreweryAsync(
            "Ghost City Brewery",
            "A brewery in a city that does not exist",
            new
            {
                breweryPostLocationId = Guid.NewGuid(),
                cityId = Guid.NewGuid(),
                addressLine1 = "1 Nowhere St",
                addressLine2 = (string?)null,
                postalCode = "00000",
                coordinates = (object?)null,
            }
        );
    }

    [When("I update a non-existent brewery")]
    public async Task WhenIUpdateANonExistentBrewery()
    {
        Guid breweryPostId = Guid.NewGuid();
        var updateData = new
        {
            breweryPostId,
            rowVersion = Convert.ToBase64String([0x00, 0x00, 0x00, 0x00]),
            breweryName = "Nonexistent",
            description = "Nonexistent",
            location = (object?)null,
        };

        HttpRequestMessage requestMessage = NewAuthenticatedRequest(
            HttpMethod.Put,
            $"/api/brewery/{breweryPostId}"
        );
        requestMessage.Content = new StringContent(
            JsonSerializer.Serialize(updateData),
            Encoding.UTF8,
            "application/json"
        );

        await SendAsync(requestMessage);
    }

    [When("I delete the brewery")]
    public async Task WhenIDeleteTheBrewery()
    {
        HttpRequestMessage requestMessage = NewAuthenticatedRequest(
            HttpMethod.Delete,
            $"/api/brewery/{GetCreatedBreweryPostId()}"
        );
        await SendAsync(requestMessage);
    }

    [Given("the brewery has a beer")]
    public async Task GivenTheBreweryHasABeer()
    {
        // The Beers slice owns the beer endpoints, so this step inserts the row directly.
        ISqlConnectionFactory connectionFactory = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>();
        await using DbConnection connection = connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await connection.ExecuteAsync(
            """
            INSERT INTO Beer.BeerPost (Name, Description, ABV, IBU, PostedByID, BeerStyleID, BrewedByID)
            SELECT N'Fixture Beer', N'A fixture beer.', 5, 20, bp.PostedByID,
                   (SELECT TOP 1 BeerStyleID FROM Beer.BeerStyle ORDER BY StyleName),
                   bp.BreweryPostID
            FROM Brewery.BreweryPost bp
            WHERE bp.BreweryPostID = @BreweryPostId;
            """,
            new { BreweryPostId = GetCreatedBreweryPostId() }
        );
    }

    [When("I delete a non-existent brewery")]
    public async Task WhenIDeleteANonExistentBrewery()
    {
        HttpRequestMessage requestMessage = NewAuthenticatedRequest(
            HttpMethod.Delete,
            $"/api/brewery/{Guid.NewGuid()}"
        );
        await SendAsync(requestMessage);
    }

    [Given("I rate the brewery {int}")]
    [When("I rate the brewery {int}")]
    public async Task WhenIRateTheBrewery(int rating)
    {
        await SendRatingAsync(GetCreatedBreweryPostId(), rating);
    }

    [When("I rate a non-existent brewery {int}")]
    public async Task WhenIRateANonExistentBrewery(int rating)
    {
        await SendRatingAsync(Guid.NewGuid(), rating);
    }

    [When("an anonymous visitor rates the brewery {int}")]
    public async Task WhenAnAnonymousVisitorRatesTheBrewery(int rating)
    {
        await SendRatingAsync(GetCreatedBreweryPostId(), rating, authenticated: false);
    }

    private async Task SendRatingAsync(Guid breweryPostId, int rating, bool authenticated = true)
    {
        HttpRequestMessage requestMessage = authenticated
            ? NewAuthenticatedRequest(HttpMethod.Put, $"/api/brewery/{breweryPostId}/rating")
            : new HttpRequestMessage(HttpMethod.Put, $"/api/brewery/{breweryPostId}/rating");
        requestMessage.Content = new StringContent(
            JsonSerializer.Serialize(new { rating }),
            Encoding.UTF8,
            "application/json"
        );
        await SendAsync(requestMessage);
    }

    private async Task<JsonElement> GetBreweryPayloadAsync()
    {
        HttpRequestMessage requestMessage = NewAuthenticatedRequest(
            HttpMethod.Get,
            $"/api/brewery/{GetCreatedBreweryPostId()}"
        );
        await SendAsync(requestMessage);

        Scenario.TryGetValue(ResponseBodyKey, out string? responseBody).Should().BeTrue();
        using JsonDocument doc = JsonDocument.Parse(responseBody!);
        return doc.RootElement.GetProperty("payload").Clone();
    }

    [Then("every brewery read should show a beer count of {int}")]
    public async Task ThenEveryBreweryReadShouldShowABeerCountOf(int expectedCount)
    {
        JsonElement byId = await GetBreweryPayloadAsync();
        byId.GetProperty("beerCount").GetInt32().Should().Be(expectedCount);

        await SendAsync(new HttpRequestMessage(HttpMethod.Get, "/api/brewery"));
        using JsonDocument doc = JsonDocument.Parse(Scenario.Get<string>(ResponseBodyKey));
        doc.RootElement.GetProperty("payload")
            .EnumerateArray()
            .Single(b => b.GetProperty("breweryPostId").GetGuid() == GetCreatedBreweryPostId())
            .GetProperty("beerCount")
            .GetInt32()
            .Should()
            .Be(expectedCount);
    }

    [Then("the returned brewery should show a beer count of {int}")]
    public void ThenTheReturnedBreweryShouldShowABeerCountOf(int expectedCount)
    {
        using JsonDocument doc = JsonDocument.Parse(Scenario.Get<string>(ResponseBodyKey));
        doc.RootElement.GetProperty("payload")
            .GetProperty("beerCount")
            .GetInt32()
            .Should()
            .Be(expectedCount);
    }

    [Then("retrieving the brewery by ID should show your rating as {int}")]
    public async Task ThenRetrievingTheBreweryByIdShouldShowYourRatingAs(int expectedRating)
    {
        JsonElement payload = await GetBreweryPayloadAsync();
        payload.GetProperty("yourRating").GetInt32().Should().Be(expectedRating);
    }

    [Then("retrieving the brewery by ID should show {int} rating")]
    public async Task ThenRetrievingTheBreweryByIdShouldShowRatingCount(int expectedCount)
    {
        JsonElement payload = await GetBreweryPayloadAsync();
        payload.GetProperty("ratingCount").GetInt32().Should().Be(expectedCount);
    }

    [Then(
        "retrieving the brewery by ID should show an average rating of {double} from {int} ratings"
    )]
    public async Task ThenRetrievingTheBreweryByIdShouldShowAnAverageRatingOf(
        double expectedAverage,
        int expectedCount
    )
    {
        JsonElement payload = await GetBreweryPayloadAsync();
        payload.GetProperty("averageRating").GetDouble().Should().Be(expectedAverage);
        payload.GetProperty("ratingCount").GetInt32().Should().Be(expectedCount);
    }

    [Then("retrieving the brewery by ID should now return HTTP status {int}")]
    public async Task ThenRetrievingTheBreweryByIdShouldNowReturnHttpStatus(int expectedCode)
    {
        HttpRequestMessage requestMessage = NewAuthenticatedRequest(
            HttpMethod.Get,
            $"/api/brewery/{GetCreatedBreweryPostId()}"
        );
        await SendAsync(requestMessage);

        Scenario
            .TryGetValue<HttpResponseMessage>(ResponseKey, out HttpResponseMessage? response)
            .Should()
            .BeTrue();
        ((int)response!.StatusCode).Should().Be(expectedCode);
    }
}
