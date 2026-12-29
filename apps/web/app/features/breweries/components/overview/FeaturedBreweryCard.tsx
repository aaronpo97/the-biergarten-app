import { Link } from 'react-router';
import type { Brewery } from '../../breweries.server';
import { formatBreweryAddress, formatCityState } from '../../utils/format-address';
import { FILLER_BREWERY_STATS } from '../../utils/filler-brewery-detail';

interface FeaturedBreweryCardProps {
    brewery: Brewery;
    onShowOnMap: () => void;
}

const FeaturedBreweryCard = ({ brewery, onShowOnMap }: FeaturedBreweryCardProps) => (
    <div className="card bg-base-100 shadow-md rounded-box">
        <div className="card-body gap-3.5 p-4 sm:p-8 md:grid md:grid-cols-[1.35fr_1fr] md:gap-10 md:items-start">
            <div className="flex flex-col gap-3.5">
                {brewery.location && (
                    <div className="text-sm font-semibold text-base-content/70">
                        {formatCityState(brewery.location)}
                    </div>
                )}
                <h3 className="font-serif text-subsection m-0 text-balance">
                    {brewery.breweryName}
                </h3>
                <p className="text-base sm:text-lg leading-snug text-pretty whitespace-pre-line m-0">
                    {brewery.description}
                </p>
                {brewery.location && (
                    <p className="text-sm text-base-content/70 m-0">
                        {formatBreweryAddress(brewery.location)}
                    </p>
                )}
                <div className="flex flex-wrap gap-3 pt-2">
                    <Link to={`/breweries/${brewery.breweryPostId}`} className="btn btn-primary">
                        View brewery
                    </Link>
                    {brewery.location?.coordinates && (
                        <button
                            type="button"
                            onClick={onShowOnMap}
                            className="btn btn-outline btn-primary"
                        >
                            Show on map
                        </button>
                    )}
                </div>
            </div>

            <div className="stats stats-vertical shadow w-full mt-4 md:mt-0">
                {FILLER_BREWERY_STATS.map((stat) => (
                    <div key={stat.label} className="stat">
                        <div className="stat-title text-xs font-bold">{stat.label}</div>
                        <div className="stat-value font-serif text-2xl">{stat.value}</div>
                    </div>
                ))}
            </div>
        </div>
    </div>
);

export default FeaturedBreweryCard;
