import { Bookmark, BookmarkSolid } from 'iconoir-react';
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
    <Link to={`/beers/${beer.id}`} className="card card-link bg-base-100 shadow relative">
        <button
            type="button"
            onClick={(e) => {
                e.preventDefault();
                e.stopPropagation();
                onToggleWantToTry(beer.id);
            }}
            aria-pressed={wantToTry}
            aria-label={`Want to try ${beer.name}`}
            className={`btn btn-circle btn-sm absolute top-3 right-3 z-10 ${
                wantToTry ? 'btn-primary' : 'btn-primary btn-outline bg-base-100'
            }`}
        >
            {wantToTry ? (
                <BookmarkSolid className="size-4" aria-hidden="true" />
            ) : (
                <Bookmark className="size-4" aria-hidden="true" />
            )}
        </button>
        <div className="card-body gap-2">
            <SrmSwatch srm={beer.srm} size="sm" />
            <h3 className="card-title text-lg">{beer.name}</h3>
            <p className="text-sm font-medium text-base-content/70 m-0">{beer.brewery}</p>
            <span className="badge border-base-300 bg-base-300 badge-sm justify-self-start">
                {beer.style}
            </span>
            <div className="flex gap-3 text-sm font-medium tabular-nums">
                <span>{beer.abv}% ABV</span>
                <span>{beer.ibu} IBU</span>
            </div>
            {beer.ratingCount && beer.avgRating !== null ? (
                <div className="flex items-center gap-1.5">
                    <StarRating value={beer.avgRating} size="xs" />
                    <span className="font-bold text-sm">{beer.avgRating.toFixed(1)}</span>
                    <span className="text-sm text-base-content/70">({beer.ratingCount})</span>
                </div>
            ) : (
                <span className="text-sm text-base-content/70">Not yet rated</span>
            )}
        </div>
    </Link>
);

export default BeerCard;
