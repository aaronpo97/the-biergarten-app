using AwesomeAssertions;
using Biergarten.Api.EmailTemplates.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Biergarten.Api.Features.Tests.Emails.Templates;

public class EmailTemplateProviderTests
{
    private const string Link = "https://example.com/users/confirm?token=abc123";

    private readonly EmailTemplateProvider _provider = new(
        new ServiceCollection().BuildServiceProvider(),
        NullLoggerFactory.Instance
    );

    [Fact]
    public async Task RenderUserRegisteredEmailAsync_IncludesUsernameAndConfirmationLink()
    {
        string html = await _provider.RenderUserRegisteredEmailAsync("Aaron", Link);

        html.Should().Contain("Aaron");
        html.Should().Contain($"href=\"{Link}\"");
    }

    [Fact]
    public async Task RenderUserRegisteredEmailAsync_RendersACompleteHtmlDocument()
    {
        string html = await _provider.RenderUserRegisteredEmailAsync("Aaron", Link);

        html.Should().Contain("<html");
        html.Should().Contain("Welcome to The Biergarten App!");
        html.Should().Contain("</html>");
    }

    [Fact]
    public async Task RenderUserRegisteredEmailAsync_HtmlEncodesUsername()
    {
        string html = await _provider.RenderUserRegisteredEmailAsync(
            "<script>alert(1)</script>",
            Link
        );

        html.Should().NotContain("<script>alert(1)</script>");
        html.Should().Contain("&lt;script&gt;alert(1)&lt;/script&gt;");
    }

    [Fact]
    public async Task RenderUserRegisteredEmailAsync_EncodesConfirmationLinkInsideTheHrefAttribute()
    {
        string html = await _provider.RenderUserRegisteredEmailAsync(
            "Aaron",
            "https://example.com/?a=1&b=\"><script>x</script>"
        );

        html.Should().NotContain("<script>x</script>");
        html.Should()
            .Contain(
                "href=\"https://example.com/?a=1&amp;b=&quot;&gt;&lt;script&gt;x&lt;/script&gt;\""
            );
    }

    [Fact]
    public async Task RenderResendConfirmationEmailAsync_IncludesUsernameAndConfirmationLink()
    {
        string html = await _provider.RenderResendConfirmationEmailAsync("Aaron", Link);

        html.Should().Contain("Aaron");
        html.Should().Contain($"href=\"{Link}\"");
    }

    [Fact]
    public async Task RenderResendConfirmationEmailAsync_HtmlEncodesUsername()
    {
        string html = await _provider.RenderResendConfirmationEmailAsync(
            "<script>alert(1)</script>",
            Link
        );

        html.Should().NotContain("<script>alert(1)</script>");
        html.Should().Contain("&lt;script&gt;alert(1)&lt;/script&gt;");
    }

    [Fact]
    public async Task RenderEmailAsync_IsRepeatableAcrossCalls()
    {
        string first = await _provider.RenderUserRegisteredEmailAsync("Aaron", Link);
        string second = await _provider.RenderUserRegisteredEmailAsync("Aaron", Link);

        second.Should().Be(first);
    }
}
