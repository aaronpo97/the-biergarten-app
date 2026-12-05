using System.Text.Json;
using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Commands.Profile.UpdateLocation;
using Biergarten.Api.Features.Users.Commands.Profile.UploadAvatar;
using Biergarten.Api.Features.Users.Commands.Profile.UploadCoverPhoto;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Api.Specs.Mocks;
using Biergarten.Data;
using Biergarten.Storage;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

[Binding]
public class UserSteps(ScenarioContext scenario) : ApiStepsBase(scenario)
{
    private const string AccessTokenKey = "accessToken";
    private const string LocationUpdateErrorKey = "locationUpdateError";
    private const string RegisteredUserIdKey = "registeredUserId";
    private const string RegisteredUsernameKey = "registeredUsername";
    private const string CurrentAvatarKeyKey = "currentAvatarKey";
    private const string PreviousAvatarKeyKey = "previousAvatarKey";
    private const string CurrentCoverKeyKey = "currentCoverKey";
    private const string PreviousCoverKeyKey = "previousCoverKey";
    private const string BiographyKey = "biography";
    private const string CityIdKey = "cityId";

    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private async Task SendAsync(HttpRequestMessage requestMessage)
    {
        HttpClient client = GetClient();
        HttpResponseMessage response = await client.SendAsync(requestMessage);
        string responseBody = await response.Content.ReadAsStringAsync();

        Scenario[ResponseKey] = response;
        Scenario[ResponseBodyKey] = responseBody;
    }

    private HttpRequestMessage NewAuthenticatedRequest(HttpMethod method, string url)
    {
        HttpRequestMessage requestMessage = new(method, url);
        if (Scenario.TryGetValue<string>(AccessTokenKey, out string? accessToken))
            requestMessage.Headers.Add("Authorization", $"Bearer {accessToken}");
        return requestMessage;
    }

    private Guid GetRegisteredUserId()
    {
        return Scenario.TryGetValue(RegisteredUserIdKey, out Guid id)
            ? id
            : throw new InvalidOperationException("registered user ID not found in scenario");
    }

    /// <summary>
    ///     Builds the smallest upload the photo validator accepts: a PNG signature padded out to
    ///     the 1 KiB minimum.
    /// </summary>
    private static IFormFile CreatePhotoFile(string fileName)
    {
        byte[] content = new byte[2048];
        PngSignature.CopyTo(content, 0);
        MemoryStream stream = new(content);

        return new FormFile(stream, 0, content.Length, "file", fileName)
        {
            Headers = new HeaderDictionary { ["Content-Type"] = "image/png" },
        };
    }

    /// <summary>
    ///     Uploads an avatar and records the object key the storage provider actually received,
    ///     rather than re-deriving the key template the handler uses.
    /// </summary>
    private async Task UploadAvatarAsync()
    {
        Guid userId = GetRegisteredUserId();

        using IServiceScope scope = GetFactory().Services.CreateScope();
        IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await mediator.Send(new UploadAvatarCommand(userId, CreatePhotoFile("avatar.png")));

        if (Scenario.TryGetValue<string>(CurrentAvatarKeyKey, out string? existing))
            Scenario[PreviousAvatarKeyKey] = existing;

        Scenario[CurrentAvatarKeyKey] = GetStorageProvider().LastUploadedKey;
    }

    /// <summary>
    ///     Uploads a cover photo, recording its key the same way
    ///     <see cref="UploadAvatarAsync" /> does.
    /// </summary>
    private async Task UploadCoverPhotoAsync()
    {
        Guid userId = GetRegisteredUserId();

        using IServiceScope scope = GetFactory().Services.CreateScope();
        IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await mediator.Send(new UploadCoverPhotoCommand(userId, CreatePhotoFile("cover.png")));

        if (Scenario.TryGetValue<string>(CurrentCoverKeyKey, out string? existing))
            Scenario[PreviousCoverKeyKey] = existing;

        Scenario[CurrentCoverKeyKey] = GetStorageProvider().LastUploadedKey;
    }

    private MockFileStorageProvider GetStorageProvider()
    {
        return (MockFileStorageProvider)
            GetFactory().Services.GetRequiredService<IFileStorageProvider>();
    }

    private string GetCurrentAvatarKey()
    {
        return Scenario.TryGetValue(CurrentAvatarKeyKey, out string? key) && key is not null
            ? key
            : throw new InvalidOperationException("no avatar has been uploaded in this scenario");
    }

    private string GetPreviousAvatarKey()
    {
        return Scenario.TryGetValue(PreviousAvatarKeyKey, out string? key) && key is not null
            ? key
            : throw new InvalidOperationException(
                "only one avatar has been uploaded in this scenario"
            );
    }

    private string GetCurrentCoverKey()
    {
        return Scenario.TryGetValue(CurrentCoverKeyKey, out string? key) && key is not null
            ? key
            : throw new InvalidOperationException(
                "no cover photo has been uploaded in this scenario"
            );
    }

    private string GetPreviousCoverKey()
    {
        return Scenario.TryGetValue(PreviousCoverKeyKey, out string? key) && key is not null
            ? key
            : throw new InvalidOperationException(
                "only one cover photo has been uploaded in this scenario"
            );
    }

    private Guid GetCityId()
    {
        return Scenario.TryGetValue(CityIdKey, out Guid id)
            ? id
            : throw new InvalidOperationException("city ID not found in scenario");
    }

    /// <summary>
    ///     Asserts that <paramref name="photoUrl" /> is something a browser can fetch -- an
    ///     absolute HTTP(S) URL -- pointing at the object stored under
    ///     <paramref name="expectedKey" />. A bare storage key would resolve against the page's
    ///     own origin, so the shape is the contract here, not just the value.
    /// </summary>
    private static Uri AssertFetchableUrl(string? photoUrl, string expectedKey)
    {
        photoUrl.Should().NotBeNullOrWhiteSpace();

        Uri.TryCreate(photoUrl, UriKind.Absolute, out Uri? uri)
            .Should()
            .BeTrue("the photo URL must be absolute, but was '{0}'", photoUrl);
        uri!.Scheme.Should().BeOneOf("http", "https");
        uri.AbsolutePath.Should().EndWith(expectedKey, "the URL must address the uploaded object");

        return uri;
    }

    private string GetAvatarUrlFromResponse() => GetStringFromResponse("avatarUrl");

    private string GetCoverPhotoUrlFromResponse() => GetStringFromResponse("coverPhotoUrl");

    private string GetStringFromResponse(string field)
    {
        Scenario.TryGetValue<string>(ResponseBodyKey, out string? responseBody).Should().BeTrue();

        using JsonDocument doc = JsonDocument.Parse(responseBody!);
        return doc.RootElement.GetProperty(field).GetString()!;
    }

    /// <summary>
    ///     Reads the public profile's <c>location</c> object, which is <c>null</c> when none is
    ///     set.
    /// </summary>
    private JsonElement GetLocationFromResponse()
    {
        Scenario.TryGetValue<string>(ResponseBodyKey, out string? responseBody).Should().BeTrue();

        using JsonDocument doc = JsonDocument.Parse(responseBody!);
        doc.RootElement.TryGetProperty("location", out JsonElement location).Should().BeTrue();
        return location.Clone();
    }

    [Given("I have uploaded an avatar")]
    public async Task GivenIHaveUploadedAnAvatar()
    {
        await UploadAvatarAsync();
    }

    [Given("I have uploaded a new avatar, replacing the previous one")]
    public async Task GivenIHaveUploadedANewAvatarReplacingThePreviousOne()
    {
        await UploadAvatarAsync();
    }

    [Given("I have uploaded a cover photo")]
    public async Task GivenIHaveUploadedACoverPhoto()
    {
        await UploadCoverPhotoAsync();
    }

    [Given("I have uploaded a new cover photo, replacing the previous one")]
    public async Task GivenIHaveUploadedANewCoverPhotoReplacingThePreviousOne()
    {
        await UploadCoverPhotoAsync();
    }

    [Given("I have uploaded {int} avatars at the same time")]
    public async Task GivenIHaveUploadedAvatarsAtTheSameTime(int count)
    {
        Guid userId = GetRegisteredUserId();

        await Task.WhenAll(
            Enumerable
                .Range(0, count)
                .Select(async _ =>
                {
                    using IServiceScope scope = GetFactory().Services.CreateScope();
                    IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Send(
                        new UploadAvatarCommand(userId, CreatePhotoFile("avatar.png"))
                    );
                })
        );
    }

    [Given("I have uploaded {int} cover photos at the same time")]
    public async Task GivenIHaveUploadedCoverPhotosAtTheSameTime(int count)
    {
        Guid userId = GetRegisteredUserId();

        await Task.WhenAll(
            Enumerable
                .Range(0, count)
                .Select(async _ =>
                {
                    using IServiceScope scope = GetFactory().Services.CreateScope();
                    IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Send(
                        new UploadCoverPhotoCommand(userId, CreatePhotoFile("cover.png"))
                    );
                })
        );
    }

    [Then("my avatar history should contain {int} avatars with exactly one active")]
    public Task ThenMyAvatarHistoryShouldContainAvatarsWithExactlyOneActive(int count) =>
        AssertPhotoHistoryAsync("Social.UserAvatar", count);

    [Then("my cover-photo history should contain {int} cover photos with exactly one active")]
    public Task ThenMyCoverPhotoHistoryShouldContainCoverPhotosWithExactlyOneActive(int count) =>
        AssertPhotoHistoryAsync("Social.UserCoverPhoto", count);

    /// <summary>
    ///     Asserts that one of the validity-period photo tables holds <paramref name="count" />
    ///     rows for the registered account, exactly one of them active.
    /// </summary>
    private async Task AssertPhotoHistoryAsync(string table, int count)
    {
        ISqlConnectionFactory factory = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>();
        await using SqlConnection connection = factory.CreateConnection();
        await connection.OpenAsync();

        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = $"""
            SELECT COUNT(*), COUNT(CASE WHEN ph.ValidTo IS NULL THEN 1 END)
            FROM {table} ph
            JOIN Social.UserProfile up ON up.UserProfileID = ph.UserProfileID
            WHERE up.UserAccountID = @UserAccountId
            """;
        command.Parameters.AddWithValue("@UserAccountId", GetRegisteredUserId());

        await using SqlDataReader reader = await command.ExecuteReaderAsync();
        (await reader.ReadAsync()).Should().BeTrue();
        reader.GetInt32(0).Should().Be(count);
        reader.GetInt32(1).Should().Be(1);
    }

    /// <summary>
    ///     Pushes the active avatar's ValidFrom ahead of the clock so that closing it at the
    ///     current time would land before ValidFrom, which the avatar range check rejects.
    /// </summary>
    [Given("my current avatar became active in the future")]
    public async Task GivenMyCurrentAvatarBecameActiveInTheFuture()
    {
        ISqlConnectionFactory factory = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>();
        await using SqlConnection connection = factory.CreateConnection();
        await connection.OpenAsync();

        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = """
            UPDATE av
            SET ValidFrom = DATEADD(HOUR, 1, SYSUTCDATETIME())
            FROM Social.UserAvatar av
            JOIN Social.UserProfile up ON up.UserProfileID = av.UserProfileID
            WHERE up.UserAccountID = @UserAccountId AND av.ValidTo IS NULL
            """;
        command.Parameters.AddWithValue("@UserAccountId", GetRegisteredUserId());

        (await command.ExecuteNonQueryAsync()).Should().Be(1);
    }

    /// <summary>
    ///     Writes the biography straight through the repository: registration creates the
    ///     profile row with an empty biography, and no endpoint edits it yet.
    /// </summary>
    [Given("I have set my biography to {string}")]
    public async Task GivenIHaveSetMyBiographyTo(string biography)
    {
        using IServiceScope scope = GetFactory().Services.CreateScope();
        IUserProfileRepository profiles =
            scope.ServiceProvider.GetRequiredService<IUserProfileRepository>();

        await profiles.UpdateBiographyAsync(
            GetRegisteredUserId(),
            biography,
            CancellationToken.None
        );

        Scenario[BiographyKey] = biography;
    }

    /// <summary>
    ///     Pushes the active cover photo's ValidFrom ahead of the clock, the cover-photo
    ///     counterpart of the avatar step above.
    /// </summary>
    [Given("my current cover photo became active in the future")]
    public async Task GivenMyCurrentCoverPhotoBecameActiveInTheFuture()
    {
        ISqlConnectionFactory factory = GetFactory()
            .Services.GetRequiredService<ISqlConnectionFactory>();
        await using SqlConnection connection = factory.CreateConnection();
        await connection.OpenAsync();

        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = """
            UPDATE cp
            SET ValidFrom = DATEADD(HOUR, 1, SYSUTCDATETIME())
            FROM Social.UserCoverPhoto cp
            JOIN Social.UserProfile up ON up.UserProfileID = cp.UserProfileID
            WHERE up.UserAccountID = @UserAccountId AND cp.ValidTo IS NULL
            """;
        command.Parameters.AddWithValue("@UserAccountId", GetRegisteredUserId());

        (await command.ExecuteNonQueryAsync()).Should().Be(1);
    }

    /// <summary>
    ///     Sends the location command directly, the way the biography step does: the command
    ///     exists but no endpoint binds it yet.
    /// </summary>
    [Given("I have set my location to that city")]
    public async Task GivenIHaveSetMyLocationToThatCity()
    {
        using IServiceScope scope = GetFactory().Services.CreateScope();
        IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        await mediator.Send(new UpdateLocationCommand(GetRegisteredUserId(), GetCityId()));
    }

    [Given("I have cleared my location")]
    public async Task GivenIHaveClearedMyLocation()
    {
        using IServiceScope scope = GetFactory().Services.CreateScope();
        IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        await mediator.Send(new UpdateLocationCommand(GetRegisteredUserId(), null));
    }

    [When("I set my location to a city that does not exist")]
    public async Task WhenISetMyLocationToACityThatDoesNotExist()
    {
        using IServiceScope scope = GetFactory().Services.CreateScope();
        IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        try
        {
            await mediator.Send(new UpdateLocationCommand(GetRegisteredUserId(), Guid.NewGuid()));
        }
        catch (Exception ex)
        {
            Scenario[LocationUpdateErrorKey] = ex;
        }
    }

    [Then("the location update should fail with a not-found error")]
    public void ThenTheLocationUpdateShouldFailWithANotFoundError()
    {
        Scenario
            .Should()
            .ContainKey(LocationUpdateErrorKey, "the command must fail for an unknown city");
        Scenario[LocationUpdateErrorKey].Should().BeOfType<NotFoundException>();
    }

    [Then("the public profile response should carry that city as my location")]
    public void ThenThePublicProfileResponseShouldCarryThatCityAsMyLocation()
    {
        JsonElement location = GetLocationFromResponse();

        location.ValueKind.Should().Be(JsonValueKind.Object);
        location.GetProperty("cityId").GetGuid().Should().Be(GetCityId());
        location.GetProperty("cityName").GetString().Should().NotBeNullOrWhiteSpace();
        location.GetProperty("stateProvinceCode").GetString().Should().NotBeNullOrWhiteSpace();
        location.GetProperty("countryCode").GetString().Should().NotBeNullOrWhiteSpace();
    }

    [Then("the public profile response should carry no location")]
    public void ThenThePublicProfileResponseShouldCarryNoLocation()
    {
        GetLocationFromResponse().ValueKind.Should().Be(JsonValueKind.Null);
    }

    [Then("the public profile response should carry my current cover photo")]
    public void ThenThePublicProfileResponseShouldCarryMyCurrentCoverPhoto()
    {
        AssertFetchableUrl(GetCoverPhotoUrlFromResponse(), GetCurrentCoverKey());
    }

    [Then("the public profile response should not carry my previous cover photo")]
    public void ThenThePublicProfileResponseShouldNotCarryMyPreviousCoverPhoto()
    {
        Uri uri = AssertFetchableUrl(GetCoverPhotoUrlFromResponse(), GetCurrentCoverKey());
        uri.AbsolutePath.Should().NotContain(GetPreviousCoverKey());
    }

    [Then("my listed account should carry my current cover photo")]
    public void ThenMyListedAccountShouldCarryMyCurrentCoverPhoto()
    {
        AssertFetchableUrl(
            GetMyListedAccount().GetProperty("coverPhotoUrl").GetString(),
            GetCurrentCoverKey()
        );
    }

    [Then("my listed account should carry that city as its location")]
    public void ThenMyListedAccountShouldCarryThatCityAsItsLocation()
    {
        GetMyListedAccount()
            .GetProperty("location")
            .GetProperty("cityId")
            .GetGuid()
            .Should()
            .Be(GetCityId());
    }

    [Then("the public profile response should carry my current avatar")]
    public void ThenThePublicProfileResponseShouldCarryMyCurrentAvatar()
    {
        AssertFetchableUrl(GetAvatarUrlFromResponse(), GetCurrentAvatarKey());
    }

    [Then("the public profile response should not carry my previous avatar")]
    public void ThenThePublicProfileResponseShouldNotCarryMyPreviousAvatar()
    {
        Uri uri = AssertFetchableUrl(GetAvatarUrlFromResponse(), GetCurrentAvatarKey());
        uri.AbsolutePath.Should().NotContain(GetPreviousAvatarKey());
    }

    [Then("my listed account should carry my current avatar")]
    public void ThenMyListedAccountShouldCarryMyCurrentAvatar()
    {
        AssertFetchableUrl(
            GetMyListedAccount().GetProperty("avatarUrl").GetString(),
            GetCurrentAvatarKey()
        );
    }

    [Then("my listed account should carry my biography")]
    public void ThenMyListedAccountShouldCarryMyBiography()
    {
        string expected =
            Scenario.TryGetValue(BiographyKey, out string? biography) && biography is not null
                ? biography
                : throw new InvalidOperationException("no biography was set in this scenario");

        GetMyListedAccount().GetProperty("biography").GetString().Should().Be(expected);
    }

    /// <summary>Finds the registered account in a listing response.</summary>
    private JsonElement GetMyListedAccount()
    {
        Scenario.TryGetValue<string>(ResponseBodyKey, out string? responseBody).Should().BeTrue();

        using JsonDocument doc = JsonDocument.Parse(responseBody!);
        doc.RootElement.ValueKind.Should().Be(JsonValueKind.Array);

        return doc
            .RootElement.EnumerateArray()
            .Should()
            .ContainSingle(item =>
                item.GetProperty("userAccountId").GetGuid() == GetRegisteredUserId()
            )
            .Subject.Clone();
    }

    [When("I retrieve the public profile by ID")]
    public async Task WhenIRetrieveThePublicProfileById()
    {
        await SendAsync(
            NewAuthenticatedRequest(HttpMethod.Get, $"/api/user/{GetRegisteredUserId()}/profile")
        );
    }

    [When("I retrieve the public profile by ID without authentication")]
    public async Task WhenIRetrieveThePublicProfileByIdWithoutAuthentication()
    {
        await SendAsync(
            new HttpRequestMessage(HttpMethod.Get, $"/api/user/{GetRegisteredUserId()}/profile")
        );
    }

    [When("I retrieve the public profile by a non-existent ID")]
    public async Task WhenIRetrieveThePublicProfileByANonExistentId()
    {
        await SendAsync(
            NewAuthenticatedRequest(HttpMethod.Get, $"/api/user/{Guid.NewGuid()}/profile")
        );
    }

    [When("I retrieve my own account without authentication")]
    public async Task WhenIRetrieveMyOwnAccountWithoutAuthentication()
    {
        await SendAsync(new HttpRequestMessage(HttpMethod.Get, "/api/user/authenticated"));
    }

    [When("I list user accounts without authentication")]
    public async Task WhenIListUserAccountsWithoutAuthentication()
    {
        await SendAsync(new HttpRequestMessage(HttpMethod.Get, "/api/user"));
    }

    [When("I list user accounts")]
    public async Task WhenIListUserAccounts()
    {
        await SendAsync(NewAuthenticatedRequest(HttpMethod.Get, "/api/user"));
    }

    [When("I retrieve my own account")]
    public async Task WhenIRetrieveMyOwnAccount()
    {
        await SendAsync(NewAuthenticatedRequest(HttpMethod.Get, "/api/user/authenticated"));
    }

    [Then("the public profile response should match the registered account")]
    public void ThenThePublicProfileResponseShouldMatchTheRegisteredAccount()
    {
        Scenario.TryGetValue<string>(ResponseBodyKey, out string? responseBody).Should().BeTrue();
        string? username = Scenario.TryGetValue<string>(RegisteredUsernameKey, out string? u)
            ? u
            : throw new InvalidOperationException("registered username not found in scenario");

        using JsonDocument doc = JsonDocument.Parse(responseBody!);
        JsonElement root = doc.RootElement;

        root.GetProperty("userAccountId").GetGuid().Should().Be(GetRegisteredUserId());
        root.GetProperty("username").GetString().Should().Be(username);
    }

    [Then("the account response should be for a different account than the registered one")]
    public void ThenTheAccountResponseShouldBeForADifferentAccountThanTheRegisteredOne()
    {
        Scenario.TryGetValue<string>(ResponseBodyKey, out string? responseBody).Should().BeTrue();

        using JsonDocument doc = JsonDocument.Parse(responseBody!);
        doc.RootElement.GetProperty("userAccountId")
            .GetGuid()
            .Should()
            .NotBe(GetRegisteredUserId());
    }
}
