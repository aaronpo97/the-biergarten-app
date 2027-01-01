namespace Biergarten.Pipeline.Infrastructure.Addresses;

/// <summary>Returns the same address for each lookup, and does not use the network.</summary>
public sealed class MockAddressService : IAddressService
{
    /// <inheritdoc />
    public Task<AddressLookupResult?> ReverseGeocodeAsync(
        double longitude,
        double latitude,
        CancellationToken cancellationToken = default
    ) =>
        Task.FromResult<AddressLookupResult?>(
            new AddressLookupResult("1 Beispielstrasse", "10115")
        );
}
