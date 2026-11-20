namespace Biergarten.Pipeline.Infrastructure.Addresses;

/// <summary>A street address resolved from coordinates by reverse geocoding.</summary>
public sealed record AddressLookupResult(string AddressLine1, string PostalCode);
