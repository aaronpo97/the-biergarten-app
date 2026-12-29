import { Link } from 'react-router';
import StarRating from '../../../../components/ui/StarRating';
import type { FillerBeer } from '../../utils/filler-brewery-detail';

interface BeerListCardProps {
    beers: FillerBeer[];
    /** Shows an "Add a beer" link when given. */
    addBeerHref?: string;
}

const BeerListCard = ({ beers, addBeerHref }: BeerListCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-3 p-4 sm:p-6">
            <div className="flex items-baseline justify-between gap-4">
                <h3 className="text-lg m-0">Beers ({beers.length})</h3>
                <div className="flex items-center gap-4">
                    {addBeerHref && (
                        <Link to={addBeerHref} className="btn btn-sm btn-primary">
                            Add a beer
                        </Link>
                    )}
                    <Link
                        to="/beers"
                        className="link link-primary inline-flex min-h-9 items-center text-sm"
                    >
                        View all beers
                    </Link>
                </div>
            </div>
            {beers.length === 0 && (
                <p className="text-sm text-base-content/70 m-0">No beers listed yet.</p>
            )}
            <div className="flex flex-col">
                {beers.map((beer) => (
                    <div
                        key={beer.id}
                        className="flex flex-col gap-2 py-3 sm:grid sm:grid-cols-[1fr_auto_auto_auto] sm:items-center sm:gap-3 sm:py-2.5 border-t border-base-content/10 first:border-t-0"
                    >
                        <div className="flex flex-col gap-0.5 min-w-0">
                            <Link
                                to={`/beers/${beer.id}`}
                                className="font-bold text-base sm:text-sm link link-hover"
                            >
                                {beer.name}
                            </Link>
                            <span className="text-sm sm:text-xs text-base-content/70 line-clamp-2">
                                {beer.description}
                            </span>
                        </div>
                        <div className="flex flex-wrap items-center gap-x-3 gap-y-1 sm:contents">
                            <span className="badge border-base-300 bg-base-300 text-xs font-semibold whitespace-nowrap">
                                {beer.style}
                            </span>
                            <span className="text-xs text-base-content/70 tabular-nums whitespace-nowrap">
                                {beer.abv.toFixed(1)}% ABV
                            </span>
                            {beer.rating === null ? (
                                <span className="text-xs text-base-content/70 whitespace-nowrap">
                                    Not yet rated
                                </span>
                            ) : (
                                <StarRating value={beer.rating} size="xs" />
                            )}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    </div>
);

export default BeerListCard;
