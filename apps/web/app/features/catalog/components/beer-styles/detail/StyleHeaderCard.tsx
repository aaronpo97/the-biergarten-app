import { Link } from 'react-router';
import type { FillerBeerStyle } from '../../../utils/filler-beer-styles';
import ColourScale from './ColourScale';
import { DETAIL_BADGE, QUIET_BUTTON } from './detail-classes';

interface StyleHeaderCardProps {
    style: FillerBeerStyle;
    beerCount?: number;
}

const StyleHeaderCard = ({ style, beerCount }: StyleHeaderCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-3 p-4">
            <ColourScale minSrm={style.minSrm} maxSrm={style.maxSrm} />

            <div className="mt-2 flex flex-wrap items-center justify-between gap-2">
                <h1 className="m-0 min-w-0 font-serif text-page text-balance">{style.name}</h1>
                <Link
                    to={`/beer-styles?family=${encodeURIComponent(style.family)}`}
                    className={`${DETAIL_BADGE} hover:border-primary hover:underline pointer-coarse:min-h-10`}
                >
                    {style.family}
                </Link>
            </div>

            <p className="m-0 text-base leading-normal">{style.description}</p>

            <div className="flex flex-wrap items-center gap-4">
                <a
                    href={style.wikipediaLink}
                    target="_blank"
                    rel="noreferrer"
                    className={QUIET_BUTTON}
                >
                    Read the history on Wikipedia
                </a>
                {beerCount !== undefined && (
                    <span className="text-base leading-normal text-base-content/70 tabular-nums">
                        {beerCount} beers on the site are brewed to this style
                    </span>
                )}
            </div>
        </div>
    </div>
);

export default StyleHeaderCard;
