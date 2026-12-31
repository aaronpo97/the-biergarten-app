import { Link } from 'react-router';
import type { Brewery, BreweryLocation } from '../../breweries.server';
import { formatBreweryAddress, formatCityState } from '../../utils/format-address';

interface BreweryCardProps {
    brewery: Brewery;
    /** 1-based position in the list; the map pin shows the same number. */
    number: number;
    selected?: boolean;
    onShowOnMap: (id: string) => void;
}

const addressLabel = (location: BreweryLocation | null) => {
    if (!location) return 'Address unavailable';
    if (!location.addressLine1.trim()) {
        return `Address unavailable, ${location.cityName}, ${location.countryName}`;
    }
    return formatBreweryAddress(location);
};

/** One numbered row of the brewery directory list. */
const BreweryCard = ({ brewery, number, selected = false, onShowOnMap }: BreweryCardProps) => (
    <li
        id={`brewery-row-${brewery.breweryPostId}`}
        aria-current={selected || undefined}
        className={`grid scroll-mt-20 grid-cols-[2rem_minmax(0,1fr)] content-start gap-x-3 border-t border-base-300 px-4 py-5 first:border-t-0 tablet:max-lg:even:border-l tablet:max-lg:nth-2:border-t-0 ${
            selected ? 'shadow-[inset_4px_0_0_var(--color-primary)]' : ''
        }`}
    >
        <span
            aria-hidden="true"
            className="flex size-8 items-center justify-center rounded-full bg-primary text-sm font-bold text-primary-content"
        >
            {number}
        </span>
        <div className="flex min-w-0 flex-col gap-2">
            <div>
                <h2 className="m-0 line-clamp-2 font-serif text-subsection leading-tight">
                    <Link to={`/breweries/${brewery.breweryPostId}`} className="link link-hover">
                        {brewery.breweryName}
                    </Link>
                </h2>
                {brewery.location && (
                    <p className="mt-1 mb-0 truncate text-sm font-semibold text-base-content/70">
                        {formatCityState(brewery.location)}
                    </p>
                )}
            </div>
            {brewery.description && <p className="m-0 line-clamp-3">{brewery.description}</p>}
            <p className="m-0 text-xs text-base-content/70">{addressLabel(brewery.location)}</p>
            {brewery.location?.coordinates && (
                <button
                    type="button"
                    onClick={() => onShowOnMap(brewery.breweryPostId)}
                    aria-label={`View ${brewery.breweryName} on map`}
                    className="btn btn-sm control-compact self-start"
                >
                    View on map
                </button>
            )}
        </div>
    </li>
);

export default BreweryCard;
