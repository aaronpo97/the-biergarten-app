namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>The exception that is thrown when the source text of a city is not available.</summary>
public sealed class EnrichmentException : Exception
{
    /// <param name="url">
    ///     The permalink of the source that failed, or <see langword="null" /> when the failure is
    ///     not related to one source.
    /// </param>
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

    /// <summary>Gets the name of the city.</summary>
    public string CityName { get; }

    /// <summary>
    ///     Gets the permalink of the source that failed, or <see langword="null" /> when the
    ///     failure is not related to one source.
    /// </summary>
    public string? Url { get; }
}
