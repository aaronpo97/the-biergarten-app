import { Link } from 'react-router';
import StarRating from '../../../../components/ui/StarRating';
import SidebarCard from '../shared/SidebarCard';
import type { FillerBeer } from '../../utils/filler-brewery-detail';

interface BeerListCardProps {
    beers: FillerBeer[];
    /** Shows an "Add a beer" link when given. */
    addBeerHref?: string;
}

const BeerListCard = ({ beers, addBeerHref }: BeerListCardProps) => (
    <SidebarCard
        title={`Beers (${beers.length})`}
        aside={
            <div className="flex flex-wrap items-center gap-2">
                {addBeerHref && (
                    <Link to={addBeerHref} className="btn btn-sm btn-primary">
                        Add a beer
                    </Link>
                )}
                <Link to="/beers" className="btn btn-sm border-base-300 bg-base-300">
                    View all beers
                </Link>
            </div>
        }
    >
        {beers.length === 0 && <p className="text-base-content/70 m-0">No beers listed yet.</p>}
        {beers.map((beer) => (
            <div
                key={beer.id}
                className="flex flex-wrap items-center gap-x-4 gap-y-2 border-t border-base-300 pt-3"
            >
                <div className="flex min-w-0 flex-[1_1_16rem] flex-col gap-1">
                    <Link
                        to={`/beers/${beer.id}`}
                        className="link link-hover font-bold wrap-anywhere"
                    >
                        {beer.name}
                    </Link>
                    <span className="line-clamp-3 text-base-content/70">{beer.description}</span>
                </div>
                <div className="flex flex-wrap items-center gap-2">
                    <span className="badge border-base-300 bg-base-300 text-xs whitespace-nowrap">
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
    </SidebarCard>
);

export default BeerListCard;
