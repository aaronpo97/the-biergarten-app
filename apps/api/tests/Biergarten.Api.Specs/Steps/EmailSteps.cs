using System.Text.Json;
using AwesomeAssertions;
using Biergarten.Api.Features.Emails.Services;
using Biergarten.Api.Specs.Mocks;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Biergarten.Api.Specs.Steps;

[Binding]
public class EmailSteps(ScenarioContext scenario) : ApiStepsBase(scenario)
{
    private MockEmailDispatcher GetDispatcher()
    {
        return (MockEmailDispatcher)GetFactory().Services.GetRequiredService<IEmailDispatcher>();
    }

    [Given("the mail server is unavailable")]
    public void GivenTheMailServerIsUnavailable()
    {
        GetDispatcher().FailWith = new InvalidOperationException("The mail server is unavailable.");
    }

    [Then("the number of registration emails dispatched should be {int}")]
    public void ThenTheNumberOfRegistrationEmailsDispatchedShouldBe(int expected)
    {
        GetDispatcher().RegistrationEmailAttempts.Should().HaveCount(expected);
    }

    [Then("the number of confirmation resend emails dispatched should be {int}")]
    public void ThenTheNumberOfConfirmationResendEmailsDispatchedShouldBe(int expected)
    {
        GetDispatcher().ResendConfirmationEmailAttempts.Should().HaveCount(expected);
    }

    [Then("the registration email should carry a confirmation token for the registered account")]
    public void ThenTheRegistrationEmailShouldCarryAConfirmationTokenForTheRegisteredAccount()
    {
        MockEmailDispatcher.RegistrationEmail email = GetDispatcher()
            .RegistrationEmailAttempts.Should()
            .ContainSingle()
            .Subject;

        email.FirstName.Should().Be("New");
        email.Email.Should().Contain("@");
        email.ConfirmationToken.Should().NotBeNullOrWhiteSpace();

        Scenario.TryGetValue<string>(ResponseBodyKey, out string? responseBody).Should().BeTrue();
        using JsonDocument response = JsonDocument.Parse(responseBody!);
        Guid registeredUserId = response
            .RootElement.GetProperty("payload")
            .GetProperty("userAccountId")
            .GetGuid();

        ReadSubjectClaim(email.ConfirmationToken).Should().Be(registeredUserId);
    }

    /// <summary>
    ///     Reads the <c>sub</c> claim from a JWT's payload without validating it; the token's
    ///     signature and lifetime are covered by the confirmation scenarios.
    /// </summary>
    private static Guid ReadSubjectClaim(string jwt)
    {
        string[] segments = jwt.Split('.');
        segments.Should().HaveCount(3, "a JWT has a header, a payload and a signature");

        string base64 = segments[1].Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');

        using JsonDocument payload = JsonDocument.Parse(Convert.FromBase64String(base64));
        return Guid.Parse(payload.RootElement.GetProperty("sub").GetString()!);
    }
}
