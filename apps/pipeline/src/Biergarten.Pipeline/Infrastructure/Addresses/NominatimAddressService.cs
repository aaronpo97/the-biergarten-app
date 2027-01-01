using System.Globalization;
using System.Text.Json;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Infrastructure.Addresses;

/// <summary>Finds addresses with the public Nominatim (OpenStreetMap) API.</summary>
public sealed partial class NominatimAddressService(
    IHttpClientFactory httpClientFactory,
    ILogger<NominatimAddressService> logger
) : IAddressService
{
    private const string ApiBase = "https://nominatim.openstreetmap.org/reverse";

    /// <summary>
    ///     The length of the <c>PostalCode</c> column in <c>Generated.Brewery</c> and
    ///     <c>BreweryPostLocation</c>.
    /// </summary>
    /// <remarks>A longer value makes the export INSERT fail.</remarks>
    private const int MaxPostalCodeLength = 20;

    /// <remarks>
    ///     If the request fails, or if the response is malformed or has no street address, the
    ///     method logs a warning and returns <see langword="null" />. The
    ///     <see cref="HttpClientNames.RateLimited" /> client keeps the requests in the limits of
    ///     the Nominatim usage policy.
    /// </remarks>
    /// <inheritdoc />
    public async Task<AddressLookupResult?> ReverseGeocodeAsync(
        double longitude,
        double latitude,
        CancellationToken cancellationToken = default
    )
    {
        string url = QueryHelpers.AddQueryString(
            ApiBase,
            new Dictionary<string, string?>
            {
                ["format"] = "jsonv2",
                ["lat"] = latitude.ToString(CultureInfo.InvariantCulture),
                ["lon"] = longitude.ToString(CultureInfo.InvariantCulture),
                ["zoom"] = "18",
                ["addressdetails"] = "1",
            }
        );

        try
        {
            HttpClient client = httpClientFactory.CreateClient(HttpClientNames.RateLimited);
            using HttpResponseMessage response = await client.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            await using Stream body = await response.Content.ReadAsStreamAsync(cancellationToken);
            using JsonDocument document = await JsonDocument.ParseAsync(
                body,
                cancellationToken: cancellationToken
            );
            return ReadAddress(document.RootElement, longitude, latitude);
        }
        catch (Exception exception)
            when (exception
                    is HttpRequestException
                        or JsonException
                        or TaskCanceledException
                        // JsonElement.GetString throws this exception for invalid UTF-8 or an
                        // incomplete surrogate pair.
                        or InvalidOperationException
                && cancellationToken.IsCancellationRequested is false
            )
        {
            LogReverseGeocodeFailed(exception, latitude, longitude);
            return null;
        }
    }

    private AddressLookupResult? ReadAddress(JsonElement root, double longitude, double latitude)
    {
        if (root.ValueKind != JsonValueKind.Object || root.TryGetProperty("error", out _))
        {
            LogNoAddressFound(latitude, longitude);
            return null;
        }
        if (
            root.TryGetProperty("address", out JsonElement address) is false
            || address.ValueKind != JsonValueKind.Object
        )
        {
            LogMissingAddressBlock(latitude, longitude);
            return null;
        }

        string houseNumber = ReadString(address, "house_number");
        string road = ReadString(address, "road");
        string postalCode = ReadPostalCode(address);
        string addressLine1 = (houseNumber.Length, road.Length) switch
        {
            (0, 0) => string.Empty,
            (0, _) => road,
            (_, 0) => houseNumber,
            _ => $"{houseNumber} {road}",
        };

        if (addressLine1.Length == 0)
        {
            LogNoStreetAddress(latitude, longitude);
            return null;
        }
        return new AddressLookupResult(addressLine1, postalCode);
    }

    private static string ReadString(JsonElement element, string key) =>
        element.TryGetProperty(key, out JsonElement value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString()?.Trim() ?? string.Empty
            : string.Empty;

    /// <summary>
    ///     Returns the first postal code, because OpenStreetMap can give more than one with ";"
    ///     between them.
    /// </summary>
    /// <remarks>
    ///     If the code is too long for the column, the method returns an empty string, so that the
    ///     brewery export does not fail.
    /// </remarks>
    private static string ReadPostalCode(JsonElement address)
    {
        string postalCode = ReadString(address, "postcode").Split(';')[0].Trim();
        return postalCode.Length <= MaxPostalCodeLength ? postalCode : string.Empty;
    }

    [LoggerMessage(LogLevel.Warning, "No address found for ({Latitude}, {Longitude})")]
    private partial void LogNoAddressFound(double latitude, double longitude);

    [LoggerMessage(LogLevel.Warning, "Reverse geocode failed for ({Latitude}, {Longitude})")]
    private partial void LogReverseGeocodeFailed(
        Exception exception,
        double latitude,
        double longitude
    );

    [LoggerMessage(LogLevel.Warning, "Response for ({Latitude}, {Longitude}) had no address block")]
    private partial void LogMissingAddressBlock(double latitude, double longitude);

    [LoggerMessage(LogLevel.Warning, "No usable street address at ({Latitude}, {Longitude})")]
    private partial void LogNoStreetAddress(double latitude, double longitude);
}
