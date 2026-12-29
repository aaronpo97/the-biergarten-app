import { Link } from 'react-router';
import SrmSwatch from './SrmSwatch';
import StarRating from '../../../../components/ui/StarRating';
import type { BeerListItem } from './types';

interface BeerCardProps {
    beer: BeerListItem;
    wantToTry: boolean;
    onToggleWantToTry: (id: string) => void;
}

const BeerCard = ({ beer, wantToTry, onToggleWantToTry }: BeerCardProps) => (
    <Link to={`/beers/${beer.id}`} className="card card-link bg-base-100 shadow-sm relative h-full">
        <div className="card-body gap-2 p-4">
            {/* Tablet cards are narrow: the swatch sits on top and Save moves to the corner. */}
            <div className="flex items-center gap-3 tablet:max-lg:flex-col tablet:max-lg:items-start">
                <SrmSwatch srm={beer.srm} size="row" />
                <div className="min-w-0 flex-1 self-stretch">
                    <h3 className="card-title text-lg leading-tight line-clamp-2 m-0">
                        {beer.name}
                    </h3>
                    <p className="text-sm text-base-content/70 truncate grow-0 m-0">
                        {beer.brewery}
                    </p>
                </div>
                <button
                    type="button"
                    onClick={(e) => {
                        e.preventDefault();
                        e.stopPropagation();
                        onToggleWantToTry(beer.id);
                    }}
                    aria-pressed={wantToTry}
                    aria-label={`Save ${beer.name}`}
                    className={`btn btn-sm z-10 px-1.5 [--size:2.25rem] tablet:max-lg:absolute tablet:max-lg:top-4 tablet:max-lg:right-3 ${
                        wantToTry ? 'btn-primary' : 'btn-ghost'
                    }`}
                >
                    Save
                </button>
            </div>
            <span className="badge h-auto self-start border-base-300 bg-base-300 text-xs">
                {beer.style}
            </span>
            <p className="text-xs tabular-nums grow-0 m-0">
                {beer.abv}% ABV · {beer.ibu} IBU
            </p>
            {beer.ratingCount && beer.avgRating !== null ? (
                <div className="flex flex-wrap items-center gap-2">
                    <StarRating value={beer.avgRating} size="xs" />
                    <span className="text-xs text-base-content/70">
                        {beer.avgRating.toFixed(1)} ({beer.ratingCount})
                    </span>
                </div>
            ) : (
                <span className="text-xs text-base-content/70">Not yet rated</span>
            )}
        </div>
    </Link>
);

export default BeerCard;
