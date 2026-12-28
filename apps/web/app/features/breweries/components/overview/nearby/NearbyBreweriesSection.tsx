import { lazy, Suspense, useEffect, useMemo, useState } from 'react';
import { useFetcher } from 'react-router';
import type { LatLngTuple } from 'leaflet';
import useDebouncedValue from '../../../../../hooks/useDebouncedValue';
import useGeolocationFix from '../../../../../hooks/useGeolocationFix';
import type { SimplifiedBrewery } from '../../../breweries.server';
import type { loader as nearbyLoader } from '../../../routes/resources/breweries-nearby';
import type { DistanceUnit } from '../../../utils/distance';
import { formatCityState } from '../../../utils/format-address';
import ChangeLocationButton from './controls/ChangeLocationButton';
import RadiusUnitControls from './controls/RadiusUnitControls';
import NearbyBreweriesHeader from './header/NearbyBreweriesHeader';
import NearbyBreweryList from './list/NearbyBreweryList';
import ClientOnlyMap from '../../shared/ClientOnlyMap';
import type { NearbyMapPin } from './map/NearbyBreweryMap';

const NearbyBreweryMap = lazy(() => import('./map/NearbyBreweryMap'));

const DEFAULT_RADIUS_KM = 120;
const RADIUS_DEBOUNCE_MS = 300;
const MAP_PLACEHOLDER_CLASS = 'skeleton min-h-[30rem] h-full w-full rounded-box';
const DEFAULT_LOCATION_LABEL = 'your location';

export interface FeaturedPin {
    id: string;
    name: string;
    latitude: number;
    longitude: number;
}

interface FallbackCenter {
    latitude: number;
    longitude: number;
    label: string;
}

interface NearbyBreweriesSectionProps {
    featured: FeaturedPin | null;
    fallbackCenter: FallbackCenter | null;
    selectedId: string | null;
    onSelect: (id: string) => void;
}

const NearbyBreweriesSection = ({
    featured,
    fallbackCenter,
    selectedId,
    onSelect,
}: NearbyBreweriesSectionProps) => {
    const [userLocation, setUserLocation] = useState<LatLngTuple | null>(null);
    const [geoAttempted, setGeoAttempted] = useState(false);
    const [radiusKm, setRadiusKm] = useState(DEFAULT_RADIUS_KM);
    const debouncedRadiusKm = useDebouncedValue(radiusKm, RADIUS_DEBOUNCE_MS);
    const [unit, setUnit] = useState<DistanceUnit>('km');
    const fetcher = useFetcher<typeof nearbyLoader>();

    const { request: requestGeolocation } = useGeolocationFix(
        (pos) => {
            setUserLocation([pos.coords.latitude, pos.coords.longitude]);
            setGeoAttempted(true);
        },
        () => setGeoAttempted(true),
        { enableHighAccuracy: true },
    );

    const center: LatLngTuple | null =
        userLocation ??
        (geoAttempted && fallbackCenter
            ? [fallbackCenter.latitude, fallbackCenter.longitude]
            : null);
    const centerLabel = userLocation
        ? DEFAULT_LOCATION_LABEL
        : (fallbackCenter?.label ?? DEFAULT_LOCATION_LABEL);
    const locationNeeded = geoAttempted && !center;

    useEffect(() => {
        if (!center) return;
        fetcher.load(
            `/breweries/nearby?latitude=${center[0]}&longitude=${center[1]}&rangeInMetres=${debouncedRadiusKm * 1000}`,
        );
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [center?.[0], center?.[1], debouncedRadiusKm]);

    const nearby: SimplifiedBrewery[] = fetcher.data?.breweries ?? [];
    const withDistance = useMemo(
        () =>
            center
                ? nearby
                      .filter((b) => b.location?.coordinates && b.distanceMetres !== null)
                      .map((b) => ({
                          brewery: b,
                          distanceMetres: b.distanceMetres as number,
                      }))
                      .sort((a, b) => a.distanceMetres - b.distanceMetres)
                : [],
        // eslint-disable-next-line react-hooks/exhaustive-deps
        [center?.[0], center?.[1], nearby],
    );

    const pins: NearbyMapPin[] = useMemo(() => {
        const base: NearbyMapPin[] = withDistance.map(({ brewery }) => ({
            id: brewery.breweryPostId,
            name: brewery.breweryName,
            cityLabel: brewery.location ? formatCityState(brewery.location) : null,
            latitude: brewery.location!.coordinates!.latitude,
            longitude: brewery.location!.coordinates!.longitude,
        }));
        if (featured && !base.some((p) => p.id === featured.id)) {
            base.push({
                id: featured.id,
                name: featured.name,
                cityLabel: null,
                latitude: featured.latitude,
                longitude: featured.longitude,
            });
        }
        return base;
    }, [withDistance, featured]);

    return (
        <section id="breweries-near-you" className="max-w-7xl mx-auto px-5 pt-11">
            <NearbyBreweriesHeader
                center={center}
                locationNeeded={locationNeeded}
                withDistance={withDistance}
                radiusKm={radiusKm}
                unit={unit}
                centerLabel={centerLabel}
            />

            <div className="grid gap-5 items-stretch md:grid-cols-[22rem_1fr]">
                <div className="flex flex-col gap-3 order-2 md:order-1">
                    <RadiusUnitControls
                        radiusKm={radiusKm}
                        unit={unit}
                        onRadiusChange={(e) => setRadiusKm(Number(e.target.value))}
                        onSelectKm={() => setUnit('km')}
                        onSelectMi={() => setUnit('mi')}
                    />
                    <NearbyBreweryList
                        withDistance={withDistance}
                        center={center}
                        radiusKm={radiusKm}
                        unit={unit}
                        selectedId={selectedId}
                        onSelect={onSelect}
                    />
                    <ChangeLocationButton onClick={requestGeolocation} />
                </div>

                <div className="order-1 md:order-2">
                    <ClientOnlyMap
                        placeholderClassName={MAP_PLACEHOLDER_CLASS}
                        render={() =>
                            center ? (
                                <Suspense fallback={<div className={MAP_PLACEHOLDER_CLASS} />}>
                                    <NearbyBreweryMap
                                        pins={pins}
                                        selectedId={selectedId}
                                        onSelect={onSelect}
                                        userLocation={userLocation}
                                        userLocationLabel={centerLabel}
                                    />
                                </Suspense>
                            ) : locationNeeded ? (
                                <div className="min-h-[30rem] h-full w-full rounded-box bg-base-100 flex items-center justify-center p-6 text-center">
                                    <p className="m-0">
                                        Share your location to see nearby breweries.
                                    </p>
                                </div>
                            ) : (
                                <div className={MAP_PLACEHOLDER_CLASS} />
                            )
                        }
                    />
                </div>
            </div>
        </section>
    );
};

export default NearbyBreweriesSection;
