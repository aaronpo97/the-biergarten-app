namespace Biergarten.Pipeline.Infrastructure.Addresses;

/// <summary>Finds a street address for the generated coordinates of a brewery.</summary>
public interface IAddressService
{
    /// <returns>The address, or <see langword="null" /> if there is no usable one.</returns>
    Task<AddressLookupResult?> ReverseGeocodeAsync(
        double longitude,
        double latitude,
        CancellationToken cancellationToken = default
    );
}
