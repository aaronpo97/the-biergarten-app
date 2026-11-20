namespace Biergarten.Pipeline.Infrastructure.Addresses;

/// <summary>Resolves a plausible street address for a brewery from its generated coordinates.</summary>
public interface IAddressService
{
    /// <returns>The resolved address, or <see langword="null" /> if no usable address could be found.</returns>
    Task<AddressLookupResult?> ReverseGeocodeAsync(
        double longitude,
        double latitude,
        CancellationToken cancellationToken = default
    );
}
