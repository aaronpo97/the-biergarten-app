using System.Globalization;
using System.Text.Json;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Infrastructure.Addresses;

/// <summary>Reverse geocodes coordinates against the public Nominatim (OpenStreetMap) API.</summary>
public sealed class NominatimAddressService(
    IHttpClientFactory httpClientFactory,
    ILogger<NominatimAddressService> logger
) : IAddressService
{
    private const string ApiBase = "https://nominatim.openstreetmap.org/reverse";

    /// <remarks>
    ///     Returns <see langword="null" /> instead of throwing on request failure, malformed
    ///     responses, or a response with no usable street address; failures are logged as
    ///     warnings. Requests go through the <see cref="HttpClientNames.RateLimited" /> client to
    ///     respect Nominatim's usage policy.
    /// </remarks>
    /// <inheritdoc />
    public async Task<AddressLookupResult?> ReverseGeocodeAsync(
        double longitude,
        double latitude,
        CancellationToken cancellationToken = default
    )
    {
        string url =
            $"{ApiBase}?format=jsonv2"
            + $"&lat={latitude.ToString(CultureInfo.InvariantCulture)}"
            + $"&lon={longitude.ToString(CultureInfo.InvariantCulture)}"
            + "&zoom=18&addressdetails=1";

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
            when (exception is HttpRequestException or JsonException or TaskCanceledException
                && cancellationToken.IsCancellationRequested is false
            )
        {
            logger.LogWarning(
                "Reverse geocode failed for ({Latitude}, {Longitude}): {Message}",
                latitude,
                longitude,
                exception.Message
            );
            return null;
        }
    }

    private AddressLookupResult? ReadAddress(JsonElement root, double longitude, double latitude)
    {
        if (root.ValueKind != JsonValueKind.Object || root.TryGetProperty("error", out _))
        {
            logger.LogWarning(
                "No address found for ({Latitude}, {Longitude})",
                latitude,
                longitude
            );
            return null;
        }
        if (
            root.TryGetProperty("address", out JsonElement address) is false
            || address.ValueKind != JsonValueKind.Object
        )
        {
            logger.LogWarning(
                "Response for ({Latitude}, {Longitude}) had no address block",
                latitude,
                longitude
            );
            return null;
        }

        string houseNumber = ReadString(address, "house_number");
        string road = ReadString(address, "road");
        string postalCode = ReadString(address, "postcode");
        string addressLine1 = (houseNumber.Length, road.Length) switch
        {
            (0, 0) => string.Empty,
            (0, _) => road,
            (_, 0) => houseNumber,
            _ => $"{houseNumber} {road}",
        };

        if (addressLine1.Length == 0)
        {
            logger.LogWarning(
                "No usable street address at ({Latitude}, {Longitude})",
                latitude,
                longitude
            );
            return null;
        }
        return new AddressLookupResult(addressLine1, postalCode);
    }

    private static string ReadString(JsonElement element, string key) =>
        element.TryGetProperty(key, out JsonElement value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;
}
