namespace Biergarten.Pipeline.Infrastructure.Addresses;

public sealed class MockAddressService : IAddressService
{
    public Task<AddressLookupResult?> ReverseGeocodeAsync(
        double longitude,
        double latitude,
        CancellationToken cancellationToken = default
    ) =>
        Task.FromResult<AddressLookupResult?>(
            new AddressLookupResult("1 Beispielstrasse", "10115")
        );
}
