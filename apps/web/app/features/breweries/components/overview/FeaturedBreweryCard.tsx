import { Link } from 'react-router';
import type { Brewery } from '../../breweries.server';
import { formatBreweryAddress } from '../../utils/format-address';
import { FILLER_BREWERY_STATS } from '../../utils/filler-brewery-detail';

interface FeaturedBreweryCardProps {
    brewery: Brewery;
    /** The UTC day (YYYY-MM-DD) of today's feature, or null when the feature is older. */
    featuredToday?: string | null;
    onShowOnMap: () => void;
}

const [founded, beersListed, houseStyle] = FILLER_BREWERY_STATS;

const FeaturedBreweryCard = ({ brewery, featuredToday, onShowOnMap }: FeaturedBreweryCardProps) => (
    <article className="card h-full bg-base-100 shadow">
        <div className="card-body gap-3 p-4">
            <div className="flex flex-wrap items-center justify-between gap-2">
                <p className="m-0 flex-none text-sm text-base-content/70">
                    {featuredToday ? 'Featured today' : 'Featured brewery'}
                </p>
                {featuredToday && (
                    <span className="badge border-base-300 bg-base-300">
                        {new Date(featuredToday).toLocaleDateString('en-CA', {
                            dateStyle: 'long',
                            timeZone: 'UTC',
                        })}
                    </span>
                )}
            </div>
            <div className="flex flex-col gap-1">
                <h2 className="card-title m-0 line-clamp-2 text-subsection">
                    {brewery.breweryName}
                </h2>
                <p className="m-0 text-sm text-base-content/70">
                    {brewery.location
                        ? formatBreweryAddress(brewery.location)
                        : 'Address unavailable'}
                </p>
            </div>
            <p className="m-0 line-clamp-3 flex-none text-base">{brewery.description}</p>
            <p className="m-0 flex-none text-sm text-base-content/70">
                Founded {founded.value}, {beersListed.value} beers listed, known for{' '}
                {houseStyle.value.toLowerCase()}.
            </p>
            <div className="card-actions gap-3">
                <Link
                    to={`/breweries/${brewery.breweryPostId}`}
                    className="btn btn-primary btn-sm control-compact"
                >
                    View brewery
                </Link>
                {brewery.location?.coordinates && (
                    <button
                        type="button"
                        onClick={onShowOnMap}
                        className="btn btn-outline btn-primary btn-sm control-compact"
                    >
                        Show on map
                    </button>
                )}
            </div>
        </div>
    </article>
);

export default FeaturedBreweryCard;
