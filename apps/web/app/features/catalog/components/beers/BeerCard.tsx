import { Bookmark, BookmarkSolid } from 'iconoir-react';
import { Link } from 'react-router';
import SrmSwatch from './SrmSwatch';
import Tooltip from '../../../../components/ui/Tooltip';
import StarRating from '../../../../components/ui/StarRating';
import type { BeerListItem } from './types';

interface BeerCardProps {
    beer: BeerListItem;
    wantToTry: boolean;
    onToggleWantToTry: (id: string) => void;
}

const BeerCard = ({ beer, wantToTry, onToggleWantToTry }: BeerCardProps) => (
    <div className="card card-link relative h-full bg-base-100 shadow-sm has-[a:focus-visible]:outline-2 has-[a:focus-visible]:outline-primary">
        <div className="card-body gap-2 p-4">
            {/* Tablet cards are narrow: the swatch sits on top and the bookmark moves to the corner. */}
            <div className="flex items-center gap-3 tablet:max-lg:flex-col tablet:max-lg:items-start">
                <SrmSwatch srm={beer.srm} size="row" />
                <div className="min-w-0 flex-1 self-stretch">
                    <h3 className="card-title text-lg leading-tight line-clamp-2 m-0">
                        {/* The ::after stretches the link over the card, so the button stays outside it. */}
                        <Link to={`/beers/${beer.id}`} className="after:absolute after:inset-0">
                            {beer.name}
                        </Link>
                    </h3>
                    <p className="text-sm text-base-content/70 truncate grow-0 m-0">
                        {beer.brewery}
                    </p>
                </div>
                {/* Negative margin centres the icon on the first title line. */}
                <Tooltip
                    text="Want to try"
                    placement="top"
                    className="relative z-10 -mt-1.5 self-start tablet:max-lg:absolute tablet:max-lg:top-4 tablet:max-lg:right-3 tablet:max-lg:mt-0"
                >
                    <button
                        type="button"
                        onClick={() => onToggleWantToTry(beer.id)}
                        aria-pressed={wantToTry}
                        aria-label={`Want to try ${beer.name}`}
                        className={`btn btn-sm btn-circle btn-ghost control-compact pointer-coarse:[--size:2.75rem]! ${
                            wantToTry ? 'text-primary' : 'text-base-content/60'
                        }`}
                    >
                        {wantToTry ? (
                            <BookmarkSolid className="size-5" aria-hidden="true" />
                        ) : (
                            <Bookmark className="size-5" aria-hidden="true" />
                        )}
                    </button>
                </Tooltip>
            </div>
            <span className="badge h-auto self-start border-base-300 bg-base-300 text-xs">
                {beer.style}
            </span>
            <p className="text-xs tabular-nums grow-0 m-0">
                {beer.abv}% ABV · {beer.ibu} IBU
            </p>
            {/* The stars paint above the link overlay, so clicks must pass through them. */}
            {beer.ratingCount && beer.avgRating !== null ? (
                <div className="pointer-events-none flex flex-wrap items-center gap-2">
                    <StarRating value={beer.avgRating} size="xs" />
                    <span className="text-xs text-base-content/70">
                        {beer.avgRating.toFixed(1)} ({beer.ratingCount})
                    </span>
                </div>
            ) : (
                <span className="text-xs text-base-content/70">Not yet rated</span>
            )}
        </div>
    </div>
);

export default BeerCard;
