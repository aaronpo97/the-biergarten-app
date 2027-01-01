using System.Data.Common;
using System.Text;
using System.Text.Json;
using AwesomeAssertions;
using Biergarten.Data;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

/// <summary>
///     Steps for the account endpoints: username, email, password, profile and account deletion.
/// </summary>
/// <remarks>
///     <see cref="AuthSteps" /> sets the access token and the registered user, and
///     <see cref="BrewerySteps" /> sets the brewery post ID.
/// </remarks>
[Binding]
public class AccountSteps(ScenarioContext scenario) : ApiStepsBase(scenario)
{
    private const string AccessTokenKey = "accessToken";
    private const string RegisteredUsernameKey = "registeredUsername";
    private const string RegisteredUserIdKey = "registeredUserId";

    private const string BreweryPostIdKey = "breweryPostId";

    private const string CurrentUsernameKey = "accountCurrentUsername";
    private const string NewUsernameKey = "accountNewUsername";
    private const string NewEmailKey = "accountNewEmail";
    private const string OtherUsernameKey = "accountOtherUsername";
    private const string OtherEmailKey = "accountOtherEmail";

    private static string NewSuffix() => Guid.NewGuid().ToString("N")[..8];

    private string GetCurrentUsername()
    {
        if (Scenario.TryGetValue(CurrentUsernameKey, out string? current) && current is not null)
            return current;

        return
            Scenario.TryGetValue(RegisteredUsernameKey, out string? registered)
            && registered is not null
            ? registered
            : throw new InvalidOperationException("registered username not found in scenario");
    }

    private string GetStored(string key, string description)
    {
        return Scenario.TryGetValue(key, out string? value) && value is not null
            ? value
            : throw new InvalidOperationException($"{description} not found in scenario");
    }

    private async Task SendJsonAsync(HttpMethod method, string url, object body)
    {
        HttpRequestMessage request = new(method, url)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json"
            ),
        };
        if (Scenario.TryGetValue(AccessTokenKey, out string? accessToken))
            request.Headers.Add("Authorization", $"Bearer {accessToken}");

        await SendAsync(request);
    }

    private async Task SendAsync(HttpRequestMessage request)
    {
        HttpResponseMessage response = await GetClient().SendAsync(request);
        Scenario[ResponseKey] = response;
        Scenario[ResponseBodyKey] = await response.Content.ReadAsStringAsync();
    }

    [Given("another account exists")]
    public async Task GivenAnotherAccountExists()
    {
        string suffix = NewSuffix();
        string username = $"other-{suffix}";
        string email = $"other-{suffix}@example.com";

        HttpRequestMessage request = new(HttpMethod.Post, "/api/auth/register")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(
                    new
                    {
                        username,
                        firstName = "Other",
                        lastName = "User",
                        email,
                        dateOfBirth = "1990-01-01",
                        password = "Password1!",
                    }
                ),
                Encoding.UTF8,
                "application/json"
            ),
        };

        HttpResponseMessage response = await GetClient().SendAsync(request);
        response.EnsureSuccessStatusCode();

        Scenario[OtherUsernameKey] = username;
        Scenario[OtherEmailKey] = email;
    }

    [When("I change my username to a new unique username")]
    public async Task WhenIChangeMyUsernameToANewUniqueUsername()
    {
        string username = $"renamed-{NewSuffix()}";
        await SendJsonAsync(HttpMethod.Patch, "/api/auth/username", new { newUsername = username });

        Scenario[NewUsernameKey] = username;
        if (((int)GetResponse().StatusCode) == 200)
            Scenario[CurrentUsernameKey] = username;
    }

    [When("I change my username to {string}")]
    public async Task WhenIChangeMyUsernameTo(string username)
    {
        await SendJsonAsync(HttpMethod.Patch, "/api/auth/username", new { newUsername = username });
    }

    [When("I change my username to the other account's username")]
    public async Task WhenIChangeMyUsernameToTheOtherAccountsUsername()
    {
        await SendJsonAsync(
            HttpMethod.Patch,
            "/api/auth/username",
            new { newUsername = GetStored(OtherUsernameKey, "other account's username") }
        );
    }

    [When("I change my email to a new unique address")]
    public async Task WhenIChangeMyEmailToANewUniqueAddress()
    {
        string email = $"renamed-{NewSuffix()}@example.com";
        await SendJsonAsync(HttpMethod.Patch, "/api/auth/email", new { newEmail = email });

        Scenario[NewEmailKey] = email;
    }

    [When("I change my email to {string}")]
    public async Task WhenIChangeMyEmailTo(string email)
    {
        await SendJsonAsync(HttpMethod.Patch, "/api/auth/email", new { newEmail = email });
    }

    [When("I change my email to the other account's email")]
    public async Task WhenIChangeMyEmailToTheOtherAccountsEmail()
    {
        await SendJsonAsync(
            HttpMethod.Patch,
            "/api/auth/email",
            new { newEmail = GetStored(OtherEmailKey, "other account's email") }
        );
    }

    [When("I change my password from {string} to {string}")]
    public async Task WhenIChangeMyPasswordFromTo(string currentPassword, string newPassword)
    {
        await SendJsonAsync(
            HttpMethod.Patch,
            "/api/auth/password",
            new { currentPassword, newPassword }
        );
    }

    [When(
        "I update my profile with first name {string}, last name {string} and date of birth {string}"
    )]
    public async Task WhenIUpdateMyProfile(string firstName, string lastName, string dateOfBirth)
    {
        if (dateOfBirth == UnderageDatePlaceholder)
            dateOfBirth = UnderageDateOfBirth();

        await SendJsonAsync(
            HttpMethod.Patch,
            "/api/auth/profile",
            new
            {
                firstName,
                lastName,
                dateOfBirth,
            }
        );
    }

    [When("I delete my account")]
    public async Task WhenIDeleteMyAccount()
    {
        HttpRequestMessage request = new(HttpMethod.Delete, "/api/auth/account");
        if (Scenario.TryGetValue(AccessTokenKey, out string? accessToken))
            request.Headers.Add("Authorization", $"Bearer {accessToken}");

        await SendAsync(request);
    }

    /// <summary>
    ///     Inserts the rows directly, because the API has no endpoint for brewery likes.
    /// </summary>
    [Given("my account has an active and a closed like of the brewery")]
    public async Task GivenMyAccountHasBreweryLikes()
    {
        await using DbConnection connection = await OpenConnectionAsync();
        await connection.ExecuteAsync(
            """
            INSERT INTO Brewery.BreweryPostLike (BreweryPostID, LikedByID, ValidFrom, ValidTo)
            VALUES
                (@BreweryPostId, @UserAccountId, DATEADD(day, -2, SYSUTCDATETIME()),
                    DATEADD(day, -1, SYSUTCDATETIME())),
                (@BreweryPostId, @UserAccountId, SYSUTCDATETIME(), NULL);
            """,
            new
            {
                BreweryPostId = Scenario.Get<Guid>(BreweryPostIdKey),
                UserAccountId = Scenario.Get<Guid>(RegisteredUserIdKey),
            }
        );
    }

    [Then("my account should have these like and rating rows:")]
    public async Task ThenMyAccountShouldHaveTheseRows(Table table)
    {
        await using DbConnection connection = await OpenConnectionAsync();
        IEnumerable<(string Table, int Active, int Closed)> rows = await connection.QueryAsync<(
            string,
            int,
            int
        )>(
            """
            SELECT t.Name,
                COUNT(CASE WHEN x.Kind IS NOT NULL AND x.ValidTo IS NULL THEN 1 END),
                COUNT(x.ValidTo)
            FROM (VALUES (N'Beer likes'), (N'Beer ratings'), (N'Brewery likes'),
                (N'Brewery ratings')) AS t (Name)
            LEFT JOIN (
                SELECT N'Beer likes' AS Kind, ValidTo FROM Beer.BeerPostLike
                WHERE LikedByID = @UserAccountId
                UNION ALL
                SELECT N'Beer ratings', ValidTo FROM Beer.BeerPostRating
                WHERE RatedByID = @UserAccountId
                UNION ALL
                SELECT N'Brewery likes', ValidTo FROM Brewery.BreweryPostLike
                WHERE LikedByID = @UserAccountId
                UNION ALL
                SELECT N'Brewery ratings', ValidTo FROM Brewery.BreweryPostRating
                WHERE RatedByID = @UserAccountId
            ) AS x ON x.Kind = t.Name
            GROUP BY t.Name;
            """,
            new { UserAccountId = Scenario.Get<Guid>(RegisteredUserIdKey) }
        );

        rows.Should()
            .BeEquivalentTo(
                table.Rows.Select(row =>
                    (row["table"], int.Parse(row["active"]), int.Parse(row["closed"]))
                )
            );
    }

    private async Task<DbConnection> OpenConnectionAsync()
    {
        DbConnection connection = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>()
            .CreateConnection();
        await connection.OpenAsync();
        return connection;
    }

    [When("I log in with the password {string}")]
    public async Task WhenILogInWithThePassword(string password)
    {
        await SendJsonAsync(
            HttpMethod.Post,
            "/api/auth/login",
            new { username = GetCurrentUsername(), password }
        );
    }

    [Then("the retrieved account should have the new username")]
    public void ThenTheRetrievedAccountShouldHaveTheNewUsername()
    {
        GetResponseRoot()
            .GetProperty("username")
            .GetString()
            .Should()
            .Be(GetStored(NewUsernameKey, "new username"));
    }

    [Then("the retrieved account should have the new email")]
    public void ThenTheRetrievedAccountShouldHaveTheNewEmail()
    {
        GetResponseRoot()
            .GetProperty("email")
            .GetString()
            .Should()
            .Be(GetStored(NewEmailKey, "new email"));
    }

    [Then("the response payload should report the email as unconfirmed")]
    public void ThenTheResponsePayloadShouldReportTheEmailAsUnconfirmed()
    {
        GetResponseRoot()
            .GetProperty("payload")
            .GetProperty("emailConfirmed")
            .GetBoolean()
            .Should()
            .BeFalse();
    }

    private HttpResponseMessage GetResponse()
    {
        Scenario
            .TryGetValue<HttpResponseMessage>(ResponseKey, out HttpResponseMessage? response)
            .Should()
            .BeTrue("No response was received from the API");
        return response!;
    }

    private JsonElement GetResponseRoot()
    {
        Scenario.TryGetValue<string>(ResponseBodyKey, out string? responseBody).Should().BeTrue();
        using JsonDocument document = JsonDocument.Parse(responseBody!);
        return document.RootElement.Clone();
    }
}
