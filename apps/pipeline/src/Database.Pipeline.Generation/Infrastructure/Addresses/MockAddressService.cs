namespace Biergarten.Pipeline.Infrastructure.Addresses;

/// <summary>Returns a fixed placeholder address for every lookup, for use without network access.</summary>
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
