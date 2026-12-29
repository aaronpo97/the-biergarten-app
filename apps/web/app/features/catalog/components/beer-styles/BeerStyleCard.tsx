import { Link } from 'react-router';
import type { FillerBeerStyle } from '../../utils/filler-beer-styles';
import { srmGradient, srmName } from '../../utils/srm-colour';
import { formatAbvRange, formatIbuRange } from '../../utils/style-lookup';

interface BeerStyleCardProps {
    style: FillerBeerStyle;
    beerCount?: number;
}

const BeerStyleCard = ({ style, beerCount }: BeerStyleCardProps) => (
    <Link
        to={`/beer-styles/${style.slug}`}
        className="card card-link card-side overflow-hidden bg-base-100 shadow"
    >
        <div
            aria-hidden="true"
            className="w-3 shrink-0 border-r border-base-content/15"
            style={{ background: srmGradient(style.minSrm, style.maxSrm) }}
        />
        <div className="card-body gap-2 p-4 sm:p-5">
            <div className="flex items-start justify-between gap-3">
                <h3 className="card-title text-lg leading-tight">{style.name}</h3>
                {beerCount !== undefined && (
                    <span className="badge border-base-300 bg-base-300 badge-sm shrink-0 tabular-nums">
                        {beerCount} listed
                    </span>
                )}
            </div>

            <p className="m-0 text-sm text-base-content/70">
                {style.family}, {srmName(style.maxSrm).toLowerCase()}
            </p>

            <p className="m-0 line-clamp-3 text-sm leading-6 text-base-content/70">
                {style.description}
            </p>

            <div className="mt-1 flex flex-wrap gap-1.5">
                <span className="badge border-base-300 bg-base-300 badge-sm tabular-nums">
                    {formatAbvRange(style)} ABV
                </span>
                <span className="badge border-base-300 bg-base-300 badge-sm tabular-nums">
                    {formatIbuRange(style)}
                </span>
            </div>
        </div>
    </Link>
);

export default BeerStyleCard;
