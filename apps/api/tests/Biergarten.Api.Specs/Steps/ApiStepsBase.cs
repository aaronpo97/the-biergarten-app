using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

/// <summary>
///     Supplies the <see cref="TestApiFactory" />, the <see cref="HttpClient" /> and the shared
///     <see cref="ScenarioContext" /> keys to the step classes.
/// </summary>
public abstract class ApiStepsBase(ScenarioContext scenario)
{
    protected ScenarioContext Scenario { get; } = scenario;

    protected const string ClientKey = "client";
    protected const string FactoryKey = "factory";
    protected const string ResponseKey = "response";
    protected const string ResponseBodyKey = "responseBody";

    /// <summary>
    ///     The text in a feature file that stands for a date of birth below the minimum age.
    /// </summary>
    protected const string UnderageDatePlaceholder = "{underage_date}";

    /// <summary>
    ///     The minimum age in <c>RegisterUserValidator</c> and <c>UpdateProfileValidator</c>.
    /// </summary>
    protected const int MinimumAgeYears = 19;

    /// <summary>The age that the placeholder gives.</summary>
    private const int UnderageYears = MinimumAgeYears - 3;

    /// <summary>Returns a date of birth that is three years below the minimum age.</summary>
    /// <remarks>
    ///     The date is not at the limit. The validators use the local <c>DateTime.Today</c> and
    ///     this method uses <c>DateTime.UtcNow</c>. Thus, the result for a date near the limit
    ///     depends on the time zone of the runner.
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
    ///     Sends a request and stores the response and its body in <see cref="ResponseKey" /> and
    ///     <see cref="ResponseBodyKey" />.
    /// </summary>
    /// <remarks>The assertion steps read these keys.</remarks>
    /// <returns>The response body.</returns>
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
