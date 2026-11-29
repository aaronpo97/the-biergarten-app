namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>A city's source text could not be produced.</summary>
public sealed class EnrichmentException : Exception
{
    /// <param name="url">The source permalink that failed, or <see langword="null" /> when the failure is not tied to one source.</param>
    public EnrichmentException(
        string cityName,
        string? url,
        string reason,
        Exception? innerException = null
    )
        : base(
            $"Enrichment failed for city '{cityName}'"
                + (url is null ? string.Empty : $" at '{url}'")
                + $": {reason}",
            innerException
        )
    {
        CityName = cityName;
        Url = url;
    }

    /// <summary>The city whose context was requested.</summary>
    public string CityName { get; }

    /// <summary>The source permalink that failed, if any.</summary>
    public string? Url { get; }
}
