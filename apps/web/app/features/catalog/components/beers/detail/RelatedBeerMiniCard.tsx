import { Link } from 'react-router';
import type { RelatedBeer } from '../types';
import SrmSwatch from '../SrmSwatch';

interface RelatedBeerMiniCardProps {
    beer: RelatedBeer;
}

const RelatedBeerMiniCard = ({ beer }: RelatedBeerMiniCardProps) => (
    <Link
        to={`/beers/${beer.id}`}
        className="flex items-center gap-2 rounded-[0.625rem] border border-base-300 p-2 transition-colors hover:border-primary focus-visible:outline-2 focus-visible:outline-primary"
    >
        <span className="size-11 shrink-0">
            <SrmSwatch srm={beer.srm} size="lg" className="rounded-lg! [&>svg]:hidden" />
        </span>
        <span className="flex flex-col min-w-0">
            <span className="line-clamp-2 text-sm font-bold wrap-anywhere">{beer.name}</span>
            <span className="text-sm text-base-content/70 truncate">{beer.style}</span>
            <span className="text-xs text-base-content/70 tabular-nums">{beer.abv}% ABV</span>
        </span>
    </Link>
);

export default RelatedBeerMiniCard;
