namespace Biergarten.Pipeline.Addresses;

public interface IAddressService
{
    Task<AddressLookupResult?> ReverseGeocodeAsync(
        double longitude,
        double latitude,
        CancellationToken cancellationToken = default
    );
}
