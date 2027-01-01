namespace Biergarten.Pipeline.Infrastructure.Addresses;

/// <summary>A street address from reverse geocoding.</summary>
public sealed record AddressLookupResult(string AddressLine1, string PostalCode);
