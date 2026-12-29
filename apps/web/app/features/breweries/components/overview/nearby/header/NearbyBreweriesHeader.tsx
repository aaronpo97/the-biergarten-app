import type { LatLngTuple } from 'leaflet';
import { formatDistance, type DistanceUnit } from '../../../../utils/distance';
import type { BreweryWithDistance } from '../types';

interface NearbyBreweriesHeaderProps {
    center: LatLngTuple | null;
    locationNeeded?: boolean;
    withDistance: BreweryWithDistance[];
    radiusKm: number;
    unit: DistanceUnit;
    centerLabel: string;
}

const NearbyBreweriesHeader = ({
    center,
    centerLabel,
    locationNeeded,
    radiusKm,
    unit,
    withDistance,
}: NearbyBreweriesHeaderProps) => {
    return (
        <div className="flex flex-wrap items-baseline justify-between gap-2">
            <h2 className="card-title m-0 text-lg">Breweries near you</h2>
            {!locationNeeded && (
                <span className="text-sm text-base-content/70">
                    {center
                        ? `${withDistance.length} within ${formatDistance(radiusKm * 1000, unit)} of ${centerLabel}`
                        : 'Finding breweries near you…'}
                </span>
            )}
        </div>
    );
};

export default NearbyBreweriesHeader;
