import { Link } from 'react-router';
import type { FillerBeerStyle } from '../../../utils/filler-beer-styles';
import ColourScale from './ColourScale';

interface StyleHeaderCardProps {
    style: FillerBeerStyle;
    beerCount?: number;
}

const StyleHeaderCard = ({ style, beerCount }: StyleHeaderCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-4 p-5 sm:p-6">
            <ColourScale minSrm={style.minSrm} maxSrm={style.maxSrm} />

            <div className="flex flex-wrap items-start justify-between gap-x-4 gap-y-2">
                <h1 className="m-0 font-serif text-3xl leading-tight font-bold text-balance sm:text-4xl">
                    {style.name}
                </h1>
                <Link
                    to={`/beer-styles?family=${encodeURIComponent(style.family)}`}
                    className="badge badge-soft badge-lg"
                >
                    {style.family}
                </Link>
            </div>

            <p className="m-0 max-w-prose leading-7 text-base-content/70">{style.description}</p>

            <div className="flex flex-wrap items-center gap-x-4 gap-y-2">
                <a
                    href={style.wikipediaLink}
                    target="_blank"
                    rel="noreferrer"
                    className="link link-primary text-sm"
                >
                    Read the history on Wikipedia
                </a>
                {beerCount !== undefined && (
                    <span className="text-sm text-base-content/70 tabular-nums">
                        {beerCount} beers on the site are brewed to this style
                    </span>
                )}
            </div>
        </div>
    </div>
);

export default StyleHeaderCard;
