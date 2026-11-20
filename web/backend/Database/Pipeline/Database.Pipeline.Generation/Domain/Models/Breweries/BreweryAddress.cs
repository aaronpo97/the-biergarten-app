using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Domain.Models.Breweries;

public sealed record BreweryAddress(
    City City,
    double Longitude,
    double Latitude,
    string AddressLine1,
    string PostalCode
);
