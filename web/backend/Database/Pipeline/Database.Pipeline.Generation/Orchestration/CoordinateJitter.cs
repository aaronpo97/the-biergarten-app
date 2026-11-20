using Biergarten.Pipeline.Domain.Models;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>
///     Displaces coordinates by a random distance and bearing, so generated breweries do not all
///     land exactly on their city's centre point.
/// </summary>
public static class CoordinateJitter
{
    private const double EarthRadiusKm = 6371.0;

    /// <summary>Default upper bound for <see cref="WithinRange" />'s <c>distanceKm</c>, used by the orchestrator when placing breweries.</summary>
    public const int MaxDistanceFromCentreKm = 5;

    /// <returns>
    ///     A point uniformly distributed within a <paramref name="distanceKm" />-kilometre radius of
    ///     <paramref name="centre" />.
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
