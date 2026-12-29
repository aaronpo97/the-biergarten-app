import { Link } from 'react-router';
import type { SimplifiedBrewery } from '../../../../breweries.server';
import { formatDistance, type DistanceUnit } from '../../../../utils/distance';
import { formatCityState } from '../../../../utils/format-address';

interface NearbyBreweryListItemProps {
    brewery: SimplifiedBrewery;
    distanceMetres: number;
    unit: DistanceUnit;
    selected: boolean;
    onSelect: (id: string) => void;
}

// The button covers the row and selects the pin; the name link sits above it.
const NearbyBreweryListItem = ({
    brewery,
    distanceMetres,
    unit,
    selected,
    onSelect,
}: NearbyBreweryListItemProps) => (
    <div
        className={`relative flex justify-between gap-3 border-t border-base-300 py-3 ${
            selected ? 'border-l-4 border-l-primary pl-2' : ''
        }`}
    >
        <button
            type="button"
            onClick={() => onSelect(brewery.breweryPostId)}
            aria-label={`Show ${brewery.breweryName} on map`}
            aria-pressed={selected}
            className="absolute inset-0 cursor-pointer rounded-field focus-visible:outline-2 focus-visible:outline-primary"
        />
        <div className="min-w-0">
            <h3 className="mb-1 line-clamp-2 font-serif text-lg leading-tight">
                <Link
                    to={`/breweries/${brewery.breweryPostId}`}
                    className="link link-hover relative z-10"
                >
                    {brewery.breweryName}
                </Link>
            </h3>
            {brewery.location && (
                <p className="m-0 truncate text-sm text-base-content/70">
                    {formatCityState(brewery.location)}
                </p>
            )}
        </div>
        <span className="text-sm whitespace-nowrap text-base-content/70">
            {formatDistance(distanceMetres, unit)}
        </span>
    </div>
);

export default NearbyBreweryListItem;
