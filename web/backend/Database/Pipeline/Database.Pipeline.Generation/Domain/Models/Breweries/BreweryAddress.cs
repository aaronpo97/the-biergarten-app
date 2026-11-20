using Biergarten.Pipeline.Models.Cities;

namespace Biergarten.Pipeline.Models.Breweries;

public sealed record BreweryAddress(
    City City,
    double Longitude,
    double Latitude,
    string AddressLine1,
    string PostalCode
);
