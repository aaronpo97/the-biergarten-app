using System.Net;
using System.Net.Sockets;
using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Emails.Services;
using Biergarten.Configuration;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Biergarten.Api.Features.Tests.Emails.Services;

public class SmtpEmailProviderTests
{
    private static IConfiguration BuildConfiguration(
        string? host = "smtp.example.com",
        string? port = "587",
        string? fromEmail = "no-reply@example.com"
    )
    {
        Mock<IConfiguration> configMock = new();
        configMock.Setup(c => c[ConfigurationKeys.SmtpHost]).Returns(host);
        configMock.Setup(c => c[ConfigurationKeys.SmtpPort]).Returns(port);
        configMock.Setup(c => c[ConfigurationKeys.SmtpFromEmail]).Returns(fromEmail);
        return configMock.Object;
    }

    [Fact]
    public void Constructor_Succeeds_WithOnlyTheRequiredSettings()
    {
        Func<SmtpEmailProvider> act = () => new SmtpEmailProvider(BuildConfiguration());

        act.Should().NotThrow();
    }

    [Fact]
    public void Constructor_Throws_WhenHostIsMissing()
    {
        Func<SmtpEmailProvider> act = () => new SmtpEmailProvider(BuildConfiguration(host: null));

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage($"*{ConfigurationKeys.SmtpHost}*");
    }

    [Fact]
    public void Constructor_Throws_WhenPortIsMissing()
    {
        Func<SmtpEmailProvider> act = () => new SmtpEmailProvider(BuildConfiguration(port: null));

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage($"*{ConfigurationKeys.SmtpPort}*");
    }

    [Theory]
    [InlineData("not-a-number")]
    [InlineData("58.7")]
    [InlineData("")]
    public void Constructor_Throws_WhenPortIsNotAnInteger(string port)
    {
        Func<SmtpEmailProvider> act = () => new SmtpEmailProvider(BuildConfiguration(port: port));

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage($"*{ConfigurationKeys.SmtpPort}*");
    }

    [Fact]
    public void Constructor_Throws_WhenFromEmailIsMissing()
    {
        Func<SmtpEmailProvider> act = () =>
            new SmtpEmailProvider(BuildConfiguration(fromEmail: null));

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage($"*{ConfigurationKeys.SmtpFromEmail}*");
    }

    [Fact]
    public async Task SendAsync_WrapsConnectionFailureInEmailDeliveryException()
    {
        // The socket has a port but does not listen, so the OS refuses each connection. The socket
        // also prevents the use of the port by a different process during the test.
        using Socket reservedSocket = new(
            AddressFamily.InterNetwork,
            SocketType.Stream,
            ProtocolType.Tcp
        );
        reservedSocket.Bind(new IPEndPoint(IPAddress.Loopback, 0));
        int reservedPort = ((IPEndPoint)reservedSocket.LocalEndPoint!).Port;

        SmtpEmailProvider provider = new(
            BuildConfiguration(host: "127.0.0.1", port: reservedPort.ToString())
        );

        Func<Task> act = () => provider.SendAsync("to@example.com", "Subject", "<p>Body</p>");

        EmailDeliveryException exception = (
            await act.Should().ThrowAsync<EmailDeliveryException>()
        ).Which;
        exception.Message.Should().StartWith("Failed to send email:");
        exception.InnerException.Should().NotBeNull();
    }
}
