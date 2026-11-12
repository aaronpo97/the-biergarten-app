import { useState } from 'react';
import useGeolocationFix from '../../../hooks/useGeolocationFix';
import { FILLER_DEFAULT_REGION_CODE, type RegionStyleStats } from '../utils/filler-style-stats';
import { nearestRegion } from '../utils/nearest-region';

export interface RegionSelection {
    region: RegionStyleStats | null;
    pending: boolean;
    fromLocation: boolean;
    select: (code: string) => void;
    requestLocation: () => void;
}

const useRegionSelection = (regions: RegionStyleStats[]): RegionSelection => {
    const [selectedCode, setSelectedCode] = useState<string | null>(null);
    const [fromLocation, setFromLocation] = useState(false);

    const { pending, request: requestLocation } = useGeolocationFix(
        (position) => {
            const match = nearestRegion(
                position.coords.latitude,
                position.coords.longitude,
                regions,
            );
            if (match) {
                setSelectedCode(match.code);
                setFromLocation(true);
            }
        },
        // Falls back to the default region rather than leaving the reader on "No
        // region selected", unless they already made a manual pick.
        () => setSelectedCode((prev) => prev ?? FILLER_DEFAULT_REGION_CODE),
    );

    return {
        region: regions.find((region) => region.code === selectedCode) ?? null,
        pending,
        fromLocation,
        select: (code: string) => {
            setSelectedCode(code);
            setFromLocation(false);
        },
        requestLocation,
    };
};

export default useRegionSelection;
