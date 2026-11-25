using AwesomeAssertions;
using Biergarten.Api.EmailTemplates.Rendering;
using Biergarten.Api.Features.Emails.Services;
using Biergarten.Configuration;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Biergarten.Api.Features.Tests.Emails.Services;

public class EmailDispatcherTests
{
    private const string BaseUrl = "https://biergarten.example";

    private readonly Mock<IConfiguration> _configMock = new();
    private readonly EmailDispatcher _dispatcher;
    private readonly Mock<IEmailProvider> _providerMock = new();
    private readonly Mock<IEmailTemplateProvider> _templateMock = new();

    public EmailDispatcherTests()
    {
        _configMock.Setup(c => c[ConfigurationKeys.WebsiteBaseUrl]).Returns(BaseUrl);
        _dispatcher = new EmailDispatcher(
            _providerMock.Object,
            _templateMock.Object,
            _configMock.Object
        );
    }

    [Fact]
    public async Task SendRegistrationEmailAsync_RendersTemplateWithConfirmationLink()
    {
        _templateMock
            .Setup(t => t.RenderUserRegisteredEmailAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync("<html/>");

        await _dispatcher.SendRegistrationEmailAsync("Aaron", "aaron@example.com", "token-123");

        _templateMock.Verify(
            t =>
                t.RenderUserRegisteredEmailAsync(
                    "Aaron",
                    $"{BaseUrl}/users/confirm?token=token-123"
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task SendRegistrationEmailAsync_SendsRenderedHtmlToTheRecipient()
    {
        _templateMock
            .Setup(t => t.RenderUserRegisteredEmailAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync("<html>welcome</html>");

        await _dispatcher.SendRegistrationEmailAsync("Aaron", "aaron@example.com", "token-123");

        _providerMock.Verify(
            p =>
                p.SendAsync(
                    "aaron@example.com",
                    "Welcome to The Biergarten App!",
                    "<html>welcome</html>",
                    true
                ),
            Times.Once
        );
        _providerMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SendResendConfirmationEmailAsync_RendersTemplateWithConfirmationLink()
    {
        _templateMock
            .Setup(t =>
                t.RenderResendConfirmationEmailAsync(It.IsAny<string>(), It.IsAny<string>())
            )
            .ReturnsAsync("<html/>");

        await _dispatcher.SendResendConfirmationEmailAsync(
            "Aaron",
            "aaron@example.com",
            "token-456"
        );

        _templateMock.Verify(
            t =>
                t.RenderResendConfirmationEmailAsync(
                    "Aaron",
                    $"{BaseUrl}/users/confirm?token=token-456"
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task SendResendConfirmationEmailAsync_SendsRenderedHtmlToTheRecipient()
    {
        _templateMock
            .Setup(t =>
                t.RenderResendConfirmationEmailAsync(It.IsAny<string>(), It.IsAny<string>())
            )
            .ReturnsAsync("<html>again</html>");

        await _dispatcher.SendResendConfirmationEmailAsync(
            "Aaron",
            "aaron@example.com",
            "token-456"
        );

        _providerMock.Verify(
            p =>
                p.SendAsync(
                    "aaron@example.com",
                    "Confirm Your Email - The Biergarten App",
                    "<html>again</html>",
                    true
                ),
            Times.Once
        );
        _providerMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SendRegistrationEmailAsync_Throws_WhenWebsiteBaseUrlIsNotConfigured()
    {
        _configMock.Setup(c => c[ConfigurationKeys.WebsiteBaseUrl]).Returns((string?)null);

        Func<Task> act = () =>
            _dispatcher.SendRegistrationEmailAsync("Aaron", "aaron@example.com", "token-123");

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage($"*{ConfigurationKeys.WebsiteBaseUrl}*");
        _providerMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SendResendConfirmationEmailAsync_Throws_WhenWebsiteBaseUrlIsNotConfigured()
    {
        _configMock.Setup(c => c[ConfigurationKeys.WebsiteBaseUrl]).Returns((string?)null);

        Func<Task> act = () =>
            _dispatcher.SendResendConfirmationEmailAsync("Aaron", "aaron@example.com", "token-456");

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage($"*{ConfigurationKeys.WebsiteBaseUrl}*");
        _providerMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SendRegistrationEmailAsync_PropagatesProviderFailure()
    {
        _templateMock
            .Setup(t => t.RenderUserRegisteredEmailAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync("<html/>");
        _providerMock
            .Setup(p =>
                p.SendAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>()
                )
            )
            .ThrowsAsync(new InvalidOperationException("smtp down"));

        Func<Task> act = () =>
            _dispatcher.SendRegistrationEmailAsync("Aaron", "aaron@example.com", "token-123");

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("smtp down");
    }
}
