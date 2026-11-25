using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>The generated street address and coordinates for a brewery, anchored to a curated city.</summary>
public sealed record BreweryAddress(
    City City,
    double Longitude,
    double Latitude,
    string AddressLine1,
    string PostalCode
);
