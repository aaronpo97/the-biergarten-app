namespace Biergarten.Pipeline.Domain.Models;

/// <summary>A geographic point in decimal degrees.</summary>
public readonly record struct GeoCoordinates(double Longitude, double Latitude);
