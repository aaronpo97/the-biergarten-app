using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

/// <summary>
///     Shared <see cref="TestApiFactory" />/<see cref="HttpClient" /> plumbing and the
///     <see cref="ScenarioContext" /> keys used to coordinate it, common to every step definition
///     class that drives the test API.
/// </summary>
public abstract class ApiStepsBase(ScenarioContext scenario)
{
    protected ScenarioContext Scenario { get; } = scenario;

    protected const string ClientKey = "client";
    protected const string FactoryKey = "factory";
    protected const string ResponseKey = "response";
    protected const string ResponseBodyKey = "responseBody";

    /// <summary>
    ///     The placeholder a feature file uses where a date of birth must fail the minimum-age
    ///     rule.
    /// </summary>
    protected const string UnderageDatePlaceholder = "{underage_date}";

    /// <summary>
    ///     The minimum age that <c>RegisterUserValidator</c> and <c>UpdateProfileValidator</c>
    ///     enforce.
    /// </summary>
    protected const int MinimumAgeYears = 19;

    /// <summary>The age the placeholder date represents: three years inside the limit.</summary>
    private const int UnderageYears = MinimumAgeYears - 3;

    /// <summary>
    ///     A date of birth well inside <see cref="MinimumAgeYears" />, so a scenario using it is
    ///     rejected on age alone.
    /// </summary>
    /// <remarks>
    ///     Deliberately not the boundary. The validators compare against local
    ///     <c>DateTime.Today</c> while this is derived from <c>DateTime.UtcNow</c>, so a date one
    ///     day inside the limit could land either side of it depending on the runner's time zone.
    ///     Testing the boundary needs an injected clock and belongs with that change.
    /// </remarks>
    protected static string UnderageDateOfBirth() =>
        DateTime.UtcNow.AddYears(-UnderageYears).ToString("yyyy-MM-dd");

    internal TestApiFactory GetFactory()
    {
        TestApiFactory? factory = Scenario.TryGetValue<TestApiFactory>(
            FactoryKey,
            out TestApiFactory? f
        )
            ? f
            : new TestApiFactory();
        Scenario[FactoryKey] = factory;
        return factory;
    }

    /// <summary>
    ///     Sends <paramref name="request" /> and stores the response and its body under
    ///     <see cref="ResponseKey" /> and <see cref="ResponseBodyKey" />, where the assertion steps
    ///     read them.
    /// </summary>
    /// <returns>
    ///     The response body, for the few steps that also need to read it directly.
    /// </returns>
    protected async Task<string> SendAndStoreAsync(HttpRequestMessage request)
    {
        HttpResponseMessage response = await GetClient().SendAsync(request);
        string responseBody = await response.Content.ReadAsStringAsync();
        Scenario[ResponseKey] = response;
        Scenario[ResponseBodyKey] = responseBody;
        return responseBody;
    }

    protected HttpClient GetClient()
    {
        if (Scenario.TryGetValue<HttpClient>(ClientKey, out HttpClient? client))
            return client;

        client = GetFactory().CreateClient();
        Scenario[ClientKey] = client;
        return client;
    }
}
