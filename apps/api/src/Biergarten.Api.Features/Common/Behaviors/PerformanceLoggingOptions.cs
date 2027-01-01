namespace Biergarten.Api.Features.Common.Behaviors;

/// <summary>
///     The settings for <see cref="PerformanceLoggingBehavior{TRequest,TResponse}" />, from the
///     <c>PerformanceLogging</c> configuration section.
/// </summary>
public sealed class PerformanceLoggingOptions
{
    public const string SectionName = "PerformanceLogging";

    /// <summary>
    ///     Gets or sets the minimum time, in milliseconds, of a request that the log reports as
    ///     slow.
    /// </summary>
    public int SlowRequestThresholdMs { get; set; } = 500;
}
