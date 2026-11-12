import type { RegionStyleStats } from './filler-style-stats';

const EARTH_RADIUS_METRES = 6_371_000;

const toRadians = (degrees: number) => (degrees * Math.PI) / 180;

export const haversineMetres = (
    fromLatitude: number,
    fromLongitude: number,
    toLatitude: number,
    toLongitude: number,
): number => {
    const deltaLatitude = toRadians(toLatitude - fromLatitude);
    const deltaLongitude = toRadians(toLongitude - fromLongitude);
    const a =
        Math.sin(deltaLatitude / 2) ** 2 +
        Math.cos(toRadians(fromLatitude)) *
            Math.cos(toRadians(toLatitude)) *
            Math.sin(deltaLongitude / 2) ** 2;

    return 2 * EARTH_RADIUS_METRES * Math.asin(Math.sqrt(a));
};

// No reverse-geocoding endpoint exists, so this matches against the nearest
// region in the list rather than the one a coordinate actually falls inside.
export const nearestRegion = (
    latitude: number,
    longitude: number,
    regions: RegionStyleStats[],
): RegionStyleStats | null => {
    let closest: RegionStyleStats | null = null;
    let closestDistance = Number.POSITIVE_INFINITY;

    regions.forEach((region) => {
        const distance = haversineMetres(latitude, longitude, region.latitude, region.longitude);
        if (distance < closestDistance) {
            closest = region;
            closestDistance = distance;
        }
    });

    return closest;
};

export const regionLabel = (region: RegionStyleStats): string =>
    `${region.regionName}, ${region.countryName}`;
