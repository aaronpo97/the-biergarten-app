import { useEffect, useMemo, useState } from 'react';
import { MapContainer, TileLayer, Marker, Popup, useMap } from 'react-leaflet';
import L, { type LatLngExpression, type LatLngTuple } from 'leaflet';
import 'leaflet/dist/leaflet.css';
import type { BreweryLocation } from '../../breweries.server';
import { formatBreweryAddress } from '../../utils/format-address';
import { OSM_ATTRIBUTION, OSM_TILE_URL } from '../../utils/leaflet-map';

export interface BreweryMapPin {
    id: string;
    name: string;
    latitude: number;
    longitude: number;
    location: BreweryLocation | null;
}

interface BreweryMapProps {
    breweries: BreweryMapPin[];
    /** List position of each listed brewery. Breweries without one show as dots. */
    numbers?: ReadonlyMap<string, number>;
    selectedId?: string | null;
    /** Changes on each selection, so that a repeated one recentres the map. */
    selectionRequest?: number;
    onSelect?: (id: string) => void;
}

const FALLBACK_CENTER: LatLngExpression = [20, 0];
const WORLD_BOUNDS: LatLngTuple[] = [
    [-90, -180],
    [90, 180],
];

const CURRENT_LOCATION_ICON = L.divIcon({
    className: 'brewery-map-current-location',
    html: '<span class="block h-3.5 w-3.5 rounded-full bg-primary border-2 border-base-100 shadow-md"></span>',
    iconSize: [14, 14],
    iconAnchor: [7, 7],
});

const makeNumberedIcon = (number: number, active: boolean) =>
    L.divIcon({
        className: '',
        html: `<span class="flex size-[34px] items-center justify-center rounded-full border-[3px] bg-primary text-sm font-bold text-primary-content shadow-md ${
            active ? 'border-base-content' : 'border-base-100'
        }">${number}</span>`,
        iconSize: [34, 34],
        iconAnchor: [17, 17],
    });

const DOT_ICON = L.divIcon({
    className: '',
    // The icon is larger than the dot to give a usable tap target.
    html: '<span class="flex size-6 items-center justify-center"><span class="block size-2.5 rounded-full bg-primary opacity-55"></span></span>',
    iconSize: [24, 24],
    iconAnchor: [12, 12],
});

const SELECTED_ZOOM = 11;

const FocusSelected = ({ pin, request }: { pin: BreweryMapPin | undefined; request: number }) => {
    const map = useMap();
    const latitude = pin?.latitude;
    const longitude = pin?.longitude;

    useEffect(() => {
        if (latitude === undefined || longitude === undefined) return;
        map.setView([latitude, longitude], Math.max(map.getZoom(), SELECTED_ZOOM), {
            animate: false,
        });
    }, [map, latitude, longitude, request]);

    return null;
};

const BreweryPopup = ({ brewery }: { brewery: BreweryMapPin }) => (
    <Popup>
        <p className="font-semibold">{brewery.name}</p>
        {brewery.location && (
            <p className="text-sm text-base-content/70">{formatBreweryAddress(brewery.location)}</p>
        )}
        <a href={`/breweries/${brewery.id}`} className="link link-primary text-sm">
            View brewery
        </a>
    </Popup>
);

const useCurrentLocation = () => {
    const [position, setPosition] = useState<LatLngTuple | null>(null);

    useEffect(() => {
        if (!navigator.geolocation) return;

        navigator.geolocation.getCurrentPosition(
            (pos) => setPosition([pos.coords.latitude, pos.coords.longitude]),
            () => setPosition(null),
            { enableHighAccuracy: true },
        );
    }, []);

    return position;
};

const CurrentLocationMarker = ({ position }: { position: LatLngTuple }) => (
    <Marker position={position} icon={CURRENT_LOCATION_ICON}>
        <Popup>Your location</Popup>
    </Marker>
);

const CURRENT_LOCATION_ZOOM = 6;

const RecenterMap = ({
    bounds,
    currentLocation,
    hasSelection,
}: {
    hasSelection: boolean;
    bounds: LatLngTuple[];
    currentLocation: LatLngTuple | null;
}) => {
    const map = useMap();

    useEffect(() => {
        // A late location fix must not move the map away from the reader's selection.
        if (hasSelection) return;

        if (currentLocation) {
            map.setView(currentLocation, CURRENT_LOCATION_ZOOM, { animate: false });
        } else if (bounds.length > 0) {
            map.fitBounds(bounds, { padding: [32, 32], maxZoom: 6, animate: false });
        }
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [map, bounds, currentLocation]);

    return null;
};

const BreweryMap = ({
    breweries,
    numbers,
    selectedId,
    selectionRequest = 0,
    onSelect,
}: BreweryMapProps) => {
    const currentLocation = useCurrentLocation();
    const bounds: LatLngTuple[] = useMemo(
        () => breweries.map((brewery): LatLngTuple => [brewery.latitude, brewery.longitude]),
        [breweries],
    );

    return (
        <MapContainer
            center={currentLocation ?? bounds[0] ?? FALLBACK_CENTER}
            zoom={4}
            scrollWheelZoom={false}
            maxBounds={WORLD_BOUNDS}
            maxBoundsViscosity={1.0}
            worldCopyJump={false}
            className="relative z-0 h-full w-full rounded-box"
        >
            <TileLayer attribution={OSM_ATTRIBUTION} url={OSM_TILE_URL} noWrap />
            <RecenterMap
                bounds={bounds}
                currentLocation={currentLocation}
                hasSelection={Boolean(selectedId)}
            />
            {currentLocation && <CurrentLocationMarker position={currentLocation} />}
            <FocusSelected
                pin={breweries.find((brewery) => brewery.id === selectedId)}
                request={selectionRequest}
            />
            {breweries.map((brewery) => {
                const position: LatLngTuple = [brewery.latitude, brewery.longitude];
                const number = numbers?.get(brewery.id);

                if (number === undefined) {
                    return (
                        <Marker
                            // react-leaflet does not update `title`, so a dot and a numbered
                            // pin need different keys.
                            key={`dot-${brewery.id}`}
                            position={position}
                            icon={DOT_ICON}
                            title={brewery.name}
                        >
                            <BreweryPopup brewery={brewery} />
                        </Marker>
                    );
                }

                return (
                    <Marker
                        key={`pin-${brewery.id}`}
                        position={position}
                        icon={makeNumberedIcon(number, brewery.id === selectedId)}
                        title={`${brewery.name}, marker ${number}`}
                        zIndexOffset={brewery.id === selectedId ? 2000 : 1000}
                        eventHandlers={{
                            click: () => onSelect?.(brewery.id),
                            // Leaflet fires click for Enter only on markers with a popup.
                            keypress: (event) => {
                                if (event.originalEvent.key === 'Enter') onSelect?.(brewery.id);
                            },
                        }}
                    />
                );
            })}
        </MapContainer>
    );
};

export default BreweryMap;
