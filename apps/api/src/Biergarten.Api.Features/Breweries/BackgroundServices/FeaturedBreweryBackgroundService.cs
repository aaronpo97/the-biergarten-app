using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Commands.FeatureBrewery;
using Biergarten.Api.Features.Breweries.Repository;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Biergarten.Api.Features.Breweries.BackgroundServices;

/// <summary>
///     Runs the featured-brewery rotation at startup and then at each UTC midnight. A failed
///     startup run is tried again after a delay that starts at 5 seconds and doubles each time.
/// </summary>
internal sealed partial class FeaturedBreweryBackgroundService(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    FeaturedBreweryRotationOptions options,
    ILogger<FeaturedBreweryBackgroundService> logger
) : BackgroundService
{
    private static readonly TimeSpan FirstRetryDelay = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int retriesLeft = options.StartupMaxRetries;
        TimeSpan retryDelay = FirstRetryDelay;

        while (!stoppingToken.IsCancellationRequested)
        {
            // Read before the run, so a run that continues past midnight is followed immediately
            // by the run for the new day.
            DateTime nextMidnightUtc = timeProvider.GetUtcNow().UtcDateTime.Date.AddDays(1);

            try
            {
                await RunOnceAsync(stoppingToken);
            }
            // Designed fallback (maintainer requirement): the database can start after the API,
            // thus a failed startup run is tried again.
            catch (Exception exception)
                when (!stoppingToken.IsCancellationRequested && retriesLeft > 0)
            {
                retriesLeft--;
                LogStartupRunRetried(exception, retryDelay, retriesLeft);
                await Task.Delay(retryDelay, timeProvider, stoppingToken);
                retryDelay *= 2;
                continue;
            }
            // Designed fallback (issue #587, scenario 12): a failed run is logged and tried
            // again at the next UTC midnight, so the API host stays up.
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                LogRotationFailed(exception, nextMidnightUtc);
            }

            // Only the startup run has retries.
            retriesLeft = 0;
            await DelayUntilAsync(nextMidnightUtc, stoppingToken);
        }
    }

    private async Task DelayUntilAsync(DateTime instantUtc, CancellationToken cancellationToken)
    {
        // A timer can fire slightly before the wall clock gets to the instant, thus check again.
        TimeSpan remaining;
        while ((remaining = instantUtc - timeProvider.GetUtcNow().UtcDateTime) > TimeSpan.Zero)
        {
            // Task.Delay drops fractions of a millisecond.
            TimeSpan delay = TimeSpan.FromMilliseconds(Math.Ceiling(remaining.TotalMilliseconds));
            await Task.Delay(delay, timeProvider, cancellationToken);
        }
    }

    private async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        ISender sender = scope.ServiceProvider.GetRequiredService<ISender>();
        FeaturedBrewerySelectionResult result = await sender.Send(
            new FeatureBreweryCommand(),
            cancellationToken
        );

        switch (result.Outcome)
        {
            case FeaturedBrewerySelectionOutcome.Featured:
                LogBreweryFeatured(result.BreweryPostId);
                break;
            case FeaturedBrewerySelectionOutcome.DayAlreadyFeatured:
                LogDayAlreadyFeatured();
                break;
            case FeaturedBrewerySelectionOutcome.NoBreweries:
                LogNoBreweries();
                break;
            default:
                throw new InvariantViolationException(
                    $"Unknown featured-brewery selection outcome '{result.Outcome}'."
                );
        }
    }

    [LoggerMessage(
        LogLevel.Information,
        "Featured-brewery rotation completed; newly featured brewery post: {BreweryPostId}"
    )]
    private partial void LogBreweryFeatured(Guid? breweryPostId);

    [LoggerMessage(
        LogLevel.Information,
        "Featured-brewery rotation completed; the day already has a featured brewery"
    )]
    private partial void LogDayAlreadyFeatured();

    [LoggerMessage(
        LogLevel.Information,
        "Featured-brewery rotation completed; there are no breweries to feature"
    )]
    private partial void LogNoBreweries();

    [LoggerMessage(
        LogLevel.Warning,
        "Featured-brewery startup run failed; retry in {Delay}, {RetriesLeft} retries left after it"
    )]
    private partial void LogStartupRunRetried(Exception exception, TimeSpan delay, int retriesLeft);

    [LoggerMessage(
        LogLevel.Error,
        "Featured-brewery rotation failed; the next attempt is at {NextAttemptUtc}"
    )]
    private partial void LogRotationFailed(Exception exception, DateTime nextAttemptUtc);
}
