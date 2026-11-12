import { Link } from 'react-router';
import type { RelatedBeer } from '../../../utils/filler-beers';
import SrmSwatch from '../SrmSwatch';

interface RelatedBeerMiniCardProps {
    beer: RelatedBeer;
}

const RelatedBeerMiniCard = ({ beer }: RelatedBeerMiniCardProps) => (
    <Link
        to={`/beers/${beer.id}`}
        className="border border-base-content/10 rounded-field p-3 flex items-center gap-3 hover:border-base-content/30 transition-colors"
    >
        <SrmSwatch srm={beer.srm} size="sm" className="h-12 w-12" />
        <span className="flex flex-col min-w-0">
            <span className="font-serif font-bold leading-tight truncate">{beer.name}</span>
            <span className="text-sm text-base-content/70 truncate">{beer.style}</span>
            <span className="text-sm text-base-content/70 tabular-nums">{beer.abv}% ABV</span>
        </span>
    </Link>
);

export default RelatedBeerMiniCard;
