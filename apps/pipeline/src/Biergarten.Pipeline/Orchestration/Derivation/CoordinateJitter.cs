using Biergarten.Pipeline.Domain.Models;

namespace Biergarten.Pipeline.Orchestration.Derivation;

/// <summary>
///     Moves coordinates by a random distance and direction, so that the breweries of a city are
///     not all at its centre.
/// </summary>
public static class CoordinateJitter
{
    private const double EarthRadiusKm = 6371.0;

    /// <summary>The maximum distance between a brewery and the centre of its city.</summary>
    public const int MaxDistanceFromCentreKm = 5;

    /// <returns>
    ///     A random point within <paramref name="distanceKm" /> kilometres of
    ///     <paramref name="centre" />. The distribution is uniform over the area.
    /// </returns>
    public static GeoCoordinates WithinRange(GeoCoordinates centre, int distanceKm, Random random)
    {
        double angleRadians = random.NextDouble() * 2.0 * Math.PI;
        double radiusKm = distanceKm * Math.Sqrt(random.NextDouble());
        double deltaLatitudeDegrees = RadiansToDegrees(
            radiusKm * Math.Cos(angleRadians) / EarthRadiusKm
        );
        double deltaLongitudeDegrees = RadiansToDegrees(
            radiusKm
                * Math.Sin(angleRadians)
                / (EarthRadiusKm * Math.Cos(DegreesToRadians(centre.Latitude)))
        );
        return new GeoCoordinates(
            centre.Longitude + deltaLongitudeDegrees,
            centre.Latitude + deltaLatitudeDegrees
        );
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;

    private static double RadiansToDegrees(double radians) => radians * 180.0 / Math.PI;
}
