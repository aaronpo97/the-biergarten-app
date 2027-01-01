using FluentValidation;

namespace Biergarten.Api.Features.Breweries.Commands;

/// <summary>
///     Holds the rules for the optional brewery details that create and update share.
/// </summary>
public static class BreweryDetailRules
{
    private const int MaximumWebsiteLength = 2048;

    /// <summary>
    ///     Accepts no value, or a year from 1000 to the configured number of years after the
    ///     current UTC year.
    /// </summary>
    /// <remarks>A future year is a planned brewery.</remarks>
    public static void FoundingYear<T>(
        this IRuleBuilder<T, short?> rule,
        FoundingYearOptions options
    ) =>
        rule.Must(year => year is null || (year >= 1000 && year <= LatestFoundingYear(options)))
            .WithMessage(_ => $"Founding year must be from 1000 to {LatestFoundingYear(options)}.");

    private static int LatestFoundingYear(FoundingYearOptions options) =>
        DateTime.UtcNow.Year + options.MaximumYearsAhead;

    /// <summary>
    ///     Accepts no value, or an absolute <c>http</c> or <c>https</c> URL.
    /// </summary>
    public static void WebsiteUrl<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(website => website is null || IsWebUrl(website))
            .WithMessage("Website must be an absolute http or https URL.")
            .MaximumLength(MaximumWebsiteLength)
            .WithMessage("Website cannot exceed 2048 characters.");

    private static bool IsWebUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out Uri? url)
        && (url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps);
}
