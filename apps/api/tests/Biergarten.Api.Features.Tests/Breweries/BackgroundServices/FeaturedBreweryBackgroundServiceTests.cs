using System.Threading.Channels;
using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.BackgroundServices;
using Biergarten.Api.Features.Breweries.Commands.FeatureBrewery;
using Biergarten.Api.Features.Breweries.Repository;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.BackgroundServices;

public class FeaturedBreweryBackgroundServiceTests
{
    private static readonly Guid Featured = Guid.NewGuid();
    private readonly Mock<ISender> _sender = new();
    private static readonly TimeSpan UntilMidnight = TimeSpan.FromHours(9);
    private readonly SignalingTimeProvider _time = new(new(2026, 12, 24, 15, 0, 0, TimeSpan.Zero));
    private readonly ChannelLogger _logger = new();

    private static CancellationToken TestToken => TestContext.Current.CancellationToken;

    public FeaturedBreweryBackgroundServiceTests() => SetupResult(FeaturedResult);

    private static FeaturedBrewerySelectionResult FeaturedResult =>
        FeaturedBrewerySelectionResult.Featured(Featured);

    private void SetupResult(FeaturedBrewerySelectionResult result) =>
        _sender
            .Setup(s => s.Send(It.IsAny<FeatureBreweryCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

    private FeaturedBreweryBackgroundService CreateService(int startupMaxRetries = 0)
    {
        ServiceProvider provider = new ServiceCollection()
            .AddScoped(_ => _sender.Object)
            .BuildServiceProvider();

        return new(
            provider.GetRequiredService<IServiceScopeFactory>(),
            _time,
            new(startupMaxRetries),
            _logger
        );
    }

    private Task<LogEntry> NextLogAsync() =>
        _logger
            .Entries.Reader.ReadAsync(TestToken)
            .AsTask()
            .WaitAsync(TimeSpan.FromSeconds(5), TestToken);

    [Fact]
    public async Task Run_LogsFeaturedBrewery()
    {
        using FeaturedBreweryBackgroundService service = CreateService();

        await service.StartAsync(TestToken);
        LogEntry entry = await NextLogAsync();
        await service.StopAsync(TestToken);

        entry.Level.Should().Be(LogLevel.Information);
        entry.Message.Should().Contain(Featured.ToString());
    }

    [Theory]
    [InlineData(FeaturedBrewerySelectionOutcome.DayAlreadyFeatured, "already has a featured")]
    [InlineData(FeaturedBrewerySelectionOutcome.NoBreweries, "no breweries")]
    public async Task Run_WithoutASelection_LogsTheCause(
        FeaturedBrewerySelectionOutcome outcome,
        string cause
    )
    {
        SetupResult(new(outcome));
        using FeaturedBreweryBackgroundService service = CreateService();

        await service.StartAsync(TestToken);
        LogEntry entry = await NextLogAsync();
        await service.StopAsync(TestToken);

        entry.Message.Should().Contain(cause);
    }

    [Fact]
    public async Task Run_WithAnUnknownOutcome_LogsTheFailure()
    {
        SetupResult(new((FeaturedBrewerySelectionOutcome)99));
        using FeaturedBreweryBackgroundService service = CreateService();

        await service.StartAsync(TestToken);
        LogEntry entry = await NextLogAsync();
        await service.StopAsync(TestToken);

        entry.Level.Should().Be(LogLevel.Error);
        entry.Exception.Should().BeOfType<InvariantViolationException>();
    }

    [Fact]
    public async Task FailedStartupRun_IsRetriedWithADoublingDelay()
    {
        _sender
            .SetupSequence(s =>
                s.Send(It.IsAny<FeatureBreweryCommand>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(new InvalidOperationException("no database"))
            .ThrowsAsync(new InvalidOperationException("no database"))
            .ReturnsAsync(FeaturedResult);
        using FeaturedBreweryBackgroundService service = CreateService(startupMaxRetries: 2);

        await service.StartAsync(TestToken);
        LogEntry first = await NextLogAsync();
        TimeSpan firstDelay = await NextTimerAsync();
        _time.Advance(firstDelay);
        LogEntry second = await NextLogAsync();
        TimeSpan secondDelay = await NextTimerAsync();
        _time.Advance(secondDelay);
        LogEntry succeeded = await NextLogAsync();
        await service.StopAsync(TestToken);

        first.Level.Should().Be(LogLevel.Warning);
        second.Level.Should().Be(LogLevel.Warning);
        firstDelay.Should().Be(TimeSpan.FromSeconds(5));
        secondDelay.Should().Be(TimeSpan.FromSeconds(10));
        succeeded.Message.Should().Contain(Featured.ToString());
    }

    [Fact]
    public async Task FailedStartupRun_AfterTheLastRetry_LogsErrorAndWaitsForMidnight()
    {
        InvalidOperationException failure = new("no database");
        _sender
            .Setup(s => s.Send(It.IsAny<FeatureBreweryCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(failure);
        using FeaturedBreweryBackgroundService service = CreateService(startupMaxRetries: 1);

        await service.StartAsync(TestToken);
        await NextLogAsync();
        _time.Advance(await NextTimerAsync());
        LogEntry failed = await NextLogAsync();
        TimeSpan wait = await NextTimerAsync();
        await service.StopAsync(TestToken);

        failed.Level.Should().Be(LogLevel.Error);
        failed.Exception.Should().BeSameAs(failure);
        wait.Should().Be(UntilMidnight - TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Run_RepeatsAtEachUtcMidnight()
    {
        using FeaturedBreweryBackgroundService service = CreateService();

        await service.StartAsync(TestToken);
        await NextLogAsync();
        TimeSpan firstWait = await NextTimerAsync();
        _time.Advance(firstWait);
        await NextLogAsync();
        TimeSpan secondWait = await NextTimerAsync();
        _time.Advance(secondWait);
        await NextLogAsync();
        await service.StopAsync(TestToken);

        firstWait.Should().Be(UntilMidnight);
        secondWait.Should().Be(TimeSpan.FromDays(1));
    }

    [Fact]
    public async Task FailedRun_LogsErrorAndRetriesAtNextMidnight()
    {
        InvalidOperationException failure = new("no database");
        _sender
            .SetupSequence(s =>
                s.Send(It.IsAny<FeatureBreweryCommand>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(failure)
            .ReturnsAsync(FeaturedResult);
        using FeaturedBreweryBackgroundService service = CreateService();

        await service.StartAsync(TestToken);
        LogEntry failed = await NextLogAsync();
        await NextTimerAsync();
        _time.Advance(UntilMidnight);
        LogEntry retried = await NextLogAsync();
        await service.StopAsync(TestToken);

        failed.Level.Should().Be(LogLevel.Error);
        failed.Exception.Should().BeSameAs(failure);
        retried.Message.Should().Contain(Featured.ToString());
    }

    [Fact]
    public async Task FailureToLogTheError_FaultsTheService()
    {
        _sender
            .Setup(s => s.Send(It.IsAny<FeatureBreweryCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("no database"));
        _logger.Failure = new IOException("log sink is down");
        using FeaturedBreweryBackgroundService service = CreateService();

        await service.StartAsync(TestToken);
        Func<Task> run = () => service.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(5), TestToken);

        await run.Should().ThrowAsync<IOException>();
    }

    private Task<TimeSpan> NextTimerAsync() =>
        _time
            .Timers.Reader.ReadAsync(TestToken)
            .AsTask()
            .WaitAsync(TimeSpan.FromSeconds(5), TestToken);

    private sealed class SignalingTimeProvider(DateTimeOffset start) : FakeTimeProvider(start)
    {
        public Channel<TimeSpan> Timers { get; } = Channel.CreateUnbounded<TimeSpan>();

        public override ITimer CreateTimer(
            TimerCallback callback,
            object? state,
            TimeSpan dueTime,
            TimeSpan period
        )
        {
            ITimer timer = base.CreateTimer(callback, state, dueTime, period);
            Timers.Writer.TryWrite(dueTime);
            return timer;
        }
    }

    private sealed record LogEntry(LogLevel Level, string Message, Exception? Exception);

    private sealed class ChannelLogger : ILogger<FeaturedBreweryBackgroundService>
    {
        public Channel<LogEntry> Entries { get; } = Channel.CreateUnbounded<LogEntry>();

        public Exception? Failure { get; set; }

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter
        )
        {
            if (Failure is not null)
                throw Failure;

            Entries.Writer.TryWrite(new(logLevel, formatter(state, exception), exception));
        }
    }
}
