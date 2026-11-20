namespace Biergarten.Pipeline.Domain.Models.Cities;

public sealed record City(
    string CityName,
    string StateProvince,
    string Iso31662,
    string Country,
    string Iso31661,
    double Longitude,
    double Latitude,
    IReadOnlyList<string> LocalLanguages,
    PostalCodeSpec PostalCode
);
