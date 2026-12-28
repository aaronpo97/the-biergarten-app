import type { Brewery, SimplifiedBrewery } from '../../../breweries.server';
import NearbyBreweriesSection from './NearbyBreweriesSection';

interface FeaturedNearbyBreweriesProps {
    featured: Brewery | null;
    /** Gives the fallback centre when the featured brewery has no coordinates. */
    locatedBrewery: SimplifiedBrewery | null;
    selectedId: string | null;
    onSelect: (id: string) => void;
}

const FeaturedNearbyBreweries = ({
    featured,
    locatedBrewery,
    selectedId,
    onSelect,
}: FeaturedNearbyBreweriesProps) => {
    const featuredPin = featured?.location?.coordinates
        ? {
              id: featured.breweryPostId,
              name: featured.breweryName,
              latitude: featured.location.coordinates.latitude,
              longitude: featured.location.coordinates.longitude,
          }
        : null;

    const centerSource = featured?.location?.coordinates
        ? featured.location
        : locatedBrewery?.location;
    const fallbackCenter = centerSource?.coordinates
        ? { ...centerSource.coordinates, label: centerSource.cityName }
        : null;

    return (
        <NearbyBreweriesSection
            featured={featuredPin}
            fallbackCenter={fallbackCenter}
            selectedId={selectedId}
            onSelect={onSelect}
        />
    );
};

export default FeaturedNearbyBreweries;
