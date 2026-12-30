import { Link } from 'react-router';
import type { FillerBeerStyle } from '../../utils/filler-beer-styles';
import { srmGradient, srmName } from '../../utils/srm-colour';
import { formatAbvRange, formatIbuRange } from '../../utils/style-lookup';

interface BeerStyleCardProps {
    style: FillerBeerStyle;
    beerCount?: number;
}

const BADGE = 'badge border-base-300 bg-base-300 text-xs whitespace-nowrap tabular-nums';

const BeerStyleCard = ({ style, beerCount }: BeerStyleCardProps) => (
    <Link to={`/beer-styles/${style.slug}`} className="card card-link bg-base-100 shadow">
        <div className="card-body gap-1 p-4">
            <div className="flex items-start justify-between gap-2">
                <h3 className="card-title m-0 line-clamp-2 text-lg leading-tight">{style.name}</h3>
                {beerCount !== undefined && (
                    <span className={`${BADGE} shrink-0`}>{beerCount} listed</span>
                )}
            </div>

            <p className="m-0 grow-0 truncate text-sm text-base-content/70">
                {style.family}, {srmName(style.maxSrm).toLowerCase()}
            </p>

            <p className="m-0 line-clamp-3 grow-0 text-[0.9375rem] leading-[1.4]">
                {style.description}
            </p>

            <div className="mt-auto flex flex-wrap items-center gap-2 pr-6">
                <span className={BADGE}>{formatAbvRange(style)} ABV</span>
                <span className={BADGE}>{formatIbuRange(style)}</span>
            </div>
        </div>
        <span
            aria-hidden="true"
            className="absolute right-4 bottom-4 h-4 w-4 rounded-full ring-1 ring-base-content/25 ring-inset"
            style={{ background: srmGradient(style.minSrm, style.maxSrm) }}
        />
    </Link>
);

export default BeerStyleCard;
