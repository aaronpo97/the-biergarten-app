import { ArrowDown, ArrowUp } from 'iconoir-react';
import { Link } from 'react-router';
import type { FillerBeerStyle } from '../../utils/filler-beer-styles';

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

const BADGE = 'badge self-start border-base-300 bg-base-300 text-xs tabular-nums';

const Tile = ({ title, children }: { title: string; children: React.ReactNode }) => (
    <div className="flex min-w-0 flex-col gap-1">
        <p className="m-0 text-sm text-base-content/70">{title}</p>
        {children}
    </div>
);

const StyleName = ({ style }: { style: FillerBeerStyle }) => (
    <h3 className="m-0 mb-1 text-lg leading-tight">
        <Link to={`/beer-styles/${style.slug}`} className="link link-hover">
            {style.name}
        </Link>
    </h3>
);

const placesLabel = (rankChange: number) => {
    if (rankChange === 0) return 'No change';
    const places = Math.abs(rankChange);
    return `${rankChange > 0 ? 'Up' : 'Down'} ${places === 1 ? '1 place' : `${places} places`}`;
};

const StyleLeaderboardRail = ({
    mostListed,
    regional,
    regionPending,
    climber,
}: StyleLeaderboardRailProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body grid grid-cols-[repeat(auto-fit,minmax(min(100%,15rem),1fr))] gap-6 p-4">
            <Tile title="Most listed on the site">
                <StyleName style={mostListed.style} />
                <span className={BADGE}>{mostListed.beerCount} beers listed</span>
            </Tile>

            <Tile
                title={regional ? `Most listed in ${regional.regionLabel}` : 'Most listed near you'}
            >
                {regional ? (
                    <>
                        <StyleName style={regional.style} />
                        <span className={BADGE}>
                            {regional.beerCount} beers listed in the region
                        </span>
                    </>
                ) : regionPending ? (
                    <div className="flex flex-col gap-1">
                        <span className="sr-only">Finding your region</span>
                        <div className="skeleton mb-1 h-5.5 w-36" />
                        <div className="skeleton h-5 w-44" />
                    </div>
                ) : (
                    <>
                        <h3 className="m-0 mb-1 text-lg leading-tight">Region unknown</h3>
                        <p className="m-0 text-sm text-base-content/70">
                            Share your location, or pick a region on the map below.
                        </p>
                    </>
                )}
            </Tile>

            <Tile title="Biggest climber this month">
                <StyleName style={climber.style} />
                <span className={`${BADGE} gap-1`}>
                    {climber.rankChange > 0 ? (
                        <ArrowUp className="h-3.5 w-3.5" aria-hidden="true" />
                    ) : climber.rankChange < 0 ? (
                        <ArrowDown className="h-3.5 w-3.5" aria-hidden="true" />
                    ) : null}
                    {placesLabel(climber.rankChange)}
                </span>
            </Tile>
        </div>
    </div>
);

export default StyleLeaderboardRail;
