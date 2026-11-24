import { ArrowDown, ArrowUp, MapPin } from 'iconoir-react';
import { Link } from 'react-router';
import type { FillerBeerStyle } from '../../utils/filler-beer-styles';
import StyleSwatch from './StyleSwatch';

export interface LeaderboardEntry {
    style: FillerBeerStyle;
    beerCount: number;
}

interface StyleLeaderboardRailProps {
    mostListed: LeaderboardEntry;
    regional: (LeaderboardEntry & { regionLabel: string }) | null;
    regionPending: boolean;
    climber: LeaderboardEntry & { rankChange: number };
}

const Tile = ({
    title,
    children,
    style,
}: {
    title: React.ReactNode;
    children: React.ReactNode;
    style: FillerBeerStyle | null;
}) => (
    <div className="stat gap-1 px-5 py-4">
        <div className="stat-title text-sm">{title}</div>
        {style && (
            <div className="stat-figure">
                <StyleSwatch minSrm={style.minSrm} maxSrm={style.maxSrm} size="lg" />
            </div>
        )}
        {children}
    </div>
);

const StyleLeaderboardRail = ({
    mostListed,
    regional,
    regionPending,
    climber,
}: StyleLeaderboardRailProps) => (
    <div className="stats stats-vertical w-full bg-base-100 shadow lg:stats-horizontal">
        <Tile title="Most listed on the site" style={mostListed.style}>
            <Link
                to={`/beer-styles/${mostListed.style.slug}`}
                className="stat-value link link-hover font-serif text-2xl sm:text-3xl"
            >
                {mostListed.style.name}
            </Link>
            <div className="stat-desc text-sm tabular-nums">
                {mostListed.beerCount} beers listed
            </div>
        </Tile>

        <Tile
            title={
                <span className="inline-flex items-center gap-1.5">
                    <MapPin className="h-4 w-4" aria-hidden="true" />
                    {regional ? `Most listed in ${regional.regionLabel}` : 'Most listed near you'}
                </span>
            }
            style={regional?.style ?? null}
        >
            {regional ? (
                <>
                    <Link
                        to={`/beer-styles/${regional.style.slug}`}
                        className="stat-value link link-hover font-serif text-2xl sm:text-3xl"
                    >
                        {regional.style.name}
                    </Link>
                    <div className="stat-desc text-sm tabular-nums">
                        {regional.beerCount} beers listed in the region
                    </div>
                </>
            ) : regionPending ? (
                <>
                    <div className="skeleton h-9 w-44" />
                    <div className="stat-desc text-sm">Finding your region</div>
                </>
            ) : (
                <>
                    <div className="stat-value font-serif text-2xl sm:text-3xl">Region unknown</div>
                    <div className="stat-desc text-sm text-wrap">
                        Share your location, or pick a region on the map below.
                    </div>
                </>
            )}
        </Tile>

        <Tile title="Biggest climber this month" style={climber.style}>
            <Link
                to={`/beer-styles/${climber.style.slug}`}
                className="stat-value link link-hover font-serif text-2xl sm:text-3xl"
            >
                {climber.style.name}
            </Link>
            <div className="stat-desc inline-flex items-center gap-1 text-sm tabular-nums">
                {climber.rankChange > 0 ? (
                    <ArrowUp className="h-4 w-4 text-success" aria-hidden="true" />
                ) : climber.rankChange < 0 ? (
                    <ArrowDown className="h-4 w-4 text-error" aria-hidden="true" />
                ) : null}
                {climber.rankChange === 0
                    ? 'No change'
                    : `${climber.rankChange > 0 ? 'Up' : 'Down'} ${
                          Math.abs(climber.rankChange) === 1
                              ? '1 place'
                              : `${Math.abs(climber.rankChange)} places`
                      }`}
            </div>
        </Tile>
    </div>
);

export default StyleLeaderboardRail;
