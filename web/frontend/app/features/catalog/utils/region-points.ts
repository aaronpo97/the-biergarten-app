import type { RegionStyleStats } from './filler-style-stats';
import { styleBySlug } from './style-lookup';

export interface RegionMapPoint {
    region: RegionStyleStats;
    topStyleName: string;
    topStyleSlug: string;
    srm: number;
    radius: number;
}

// Kept out of the map component so that importing it does not pull Leaflet into
// the server bundle; Leaflet touches `window` at import time.
export const toRegionPoints = (regions: RegionStyleStats[]): RegionMapPoint[] => {
    const maxCount = Math.max(...regions.map((region) => region.beerCount), 1);

    return regions.flatMap((region) => {
        const top = region.styles[0];
        const style = top ? styleBySlug(top.slug) : null;
        if (!top || !style) return [];

        return [
            {
                region,
                topStyleName: top.name,
                topStyleSlug: top.slug,
                srm: style.maxSrm,
                radius: 5 + Math.round((region.beerCount / maxCount) * 9),
            },
        ];
    });
};
