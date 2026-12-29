import { MapContainer, TileLayer, Marker, Popup } from 'react-leaflet';
import type { LatLngTuple } from 'leaflet';
import 'leaflet/dist/leaflet.css';
import { OSM_ATTRIBUTION, OSM_TILE_URL } from '../../utils/leaflet-map';

interface BreweryLocationMapProps {
    latitude: number;
    longitude: number;
    label: string;
}

const ZOOM = 15;

const BreweryLocationMap = ({ latitude, longitude, label }: BreweryLocationMapProps) => {
    const position: LatLngTuple = [latitude, longitude];

    return (
        <MapContainer
            center={position}
            zoom={ZOOM}
            scrollWheelZoom={false}
            className="aspect-2/1 max-h-40 w-full rounded-field relative z-0"
        >
            <TileLayer attribution={OSM_ATTRIBUTION} url={OSM_TILE_URL} noWrap />
            <Marker position={position}>
                <Popup>{label}</Popup>
            </Marker>
        </MapContainer>
    );
};

export default BreweryLocationMap;
