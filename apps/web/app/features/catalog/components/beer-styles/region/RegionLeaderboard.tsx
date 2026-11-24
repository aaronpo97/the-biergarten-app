import { Link } from 'react-router';
import type { RegionStyleStats } from '../../../utils/filler-style-stats';
import { srmName } from '../../../utils/srm-colour';
import { styleBySlug } from '../../../utils/style-lookup';
import StyleSwatch from '../StyleSwatch';

interface RegionLeaderboardProps {
    region: RegionStyleStats;
    fromLocation: boolean;
}

const RegionLeaderboard = ({ region, fromLocation }: RegionLeaderboardProps) => {
    const maxCount = Math.max(...region.styles.map((entry) => entry.beerCount), 1);

    return (
        <div className="card bg-base-100 shadow">
            <div className="card-body gap-4 p-5 sm:p-6">
                <div>
                    <h3 className="card-title text-xl leading-tight">
                        {region.regionName}, {region.countryName}
                    </h3>
                    <p className="m-0 text-sm text-base-content/70 tabular-nums">
                        {region.beerCount} beers listed across {region.styles.length} styles
                        {fromLocation && ', nearest region to you'}
                    </p>
                </div>

                <ol className="m-0 flex list-none flex-col gap-3 p-0">
                    {region.styles.map((entry, index) => {
                        const style = styleBySlug(entry.slug);

                        return (
                            <li key={entry.slug} className="flex flex-col gap-1.5">
                                <div className="flex items-center gap-3">
                                    <span className="w-4 shrink-0 text-sm text-base-content/70 tabular-nums">
                                        {index + 1}
                                    </span>
                                    {style && (
                                        <StyleSwatch
                                            minSrm={style.minSrm}
                                            maxSrm={style.maxSrm}
                                            size="sm"
                                        />
                                    )}
                                    <Link
                                        to={`/beer-styles/${entry.slug}`}
                                        className="link link-hover grow font-semibold"
                                    >
                                        {entry.name}
                                    </Link>
                                    <span className="shrink-0 text-sm text-base-content/70 tabular-nums">
                                        {entry.beerCount}
                                    </span>
                                </div>
                                <div className="flex items-center gap-2 pl-7">
                                    <progress
                                        className="progress progress-primary h-1.5"
                                        value={entry.beerCount}
                                        max={maxCount}
                                        aria-label={`${entry.name}, ${entry.beerCount} beers listed`}
                                    />
                                    {style && (
                                        <span className="shrink-0 text-xs text-base-content/70">
                                            {srmName(style.maxSrm)}
                                        </span>
                                    )}
                                </div>
                            </li>
                        );
                    })}
                </ol>
            </div>
        </div>
    );
};

export default RegionLeaderboard;
