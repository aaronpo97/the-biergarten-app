import { useEffect } from 'react';
import { Link } from 'react-router';
import { CircleMarker, MapContainer, Popup, TileLayer, useMap } from 'react-leaflet';
import 'leaflet/dist/leaflet.css';
import { srmHex, srmName } from '../../../utils/srm-colour';
import type { RegionMapPoint } from '../../../utils/region-points';

const WORLD_CENTER: [number, number] = [25, 5];
const WORLD_ZOOM = 2;

interface RegionStyleMapProps {
    points: RegionMapPoint[];
    selectedCode: string | null;
    onSelect: (code: string) => void;
}

const FlyToSelected = ({
    points,
    selectedCode,
}: {
    points: RegionMapPoint[];
    selectedCode: string | null;
}) => {
    const map = useMap();

    useEffect(() => {
        if (!selectedCode) return;
        const point = points.find(({ region }) => region.code === selectedCode);
        if (!point) return;
        map.flyTo([point.region.latitude, point.region.longitude], Math.max(map.getZoom(), 4), {
            duration: 0.8,
        });
    }, [map, points, selectedCode]);

    return null;
};

const RegionStyleMap = ({ points, selectedCode, onSelect }: RegionStyleMapProps) => (
    <MapContainer
        center={WORLD_CENTER}
        zoom={WORLD_ZOOM}
        minZoom={2}
        scrollWheelZoom={false}
        className="relative z-0 aspect-[2/1] min-h-64 max-h-[27.5rem] w-full rounded-[0.625rem]"
    >
        <TileLayer
            attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
            url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        />
        <FlyToSelected points={points} selectedCode={selectedCode} />
        {points.map((point) => {
            const selected = point.region.code === selectedCode;
            return (
                <CircleMarker
                    key={point.region.code}
                    center={[point.region.latitude, point.region.longitude]}
                    radius={selected ? point.radius + 4 : point.radius}
                    pathOptions={{
                        color: '#fff',
                        weight: selected ? 4 : 1.5,
                        fillColor: srmHex(point.srm),
                        fillOpacity: 0.9,
                    }}
                    eventHandlers={{ click: () => onSelect(point.region.code) }}
                >
                    <Popup>
                        <p className="font-serif font-semibold">
                            {point.region.regionName}, {point.region.countryName}
                        </p>
                        <p className="text-sm">
                            Drinks mostly {point.topStyleName}
                            <br />
                            <span className="text-base-content/70 tabular-nums">
                                {point.region.beerCount} beers listed,{' '}
                                {srmName(point.srm).toLowerCase()}
                            </span>
                        </p>
                        <Link
                            to={`/beer-styles/${point.topStyleSlug}`}
                            className="link link-primary text-sm"
                        >
                            Open {point.topStyleName}
                        </Link>
                    </Popup>
                </CircleMarker>
            );
        })}
    </MapContainer>
);

export default RegionStyleMap;
