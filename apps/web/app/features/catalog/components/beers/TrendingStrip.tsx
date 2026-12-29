import { Link } from 'react-router';
import SrmSwatch from './SrmSwatch';

export interface TrendingStripItem {
    id: string;
    name: string;
    brewery: string;
    srm: number | null;
    metricLabel: string;
}

interface TrendingStripProps {
    items: TrendingStripItem[];
    mode: 'trending' | 'newly-added';
    onModeChange: (mode: 'trending' | 'newly-added') => void;
}

const MODES = [
    ['trending', 'Trending'],
    ['newly-added', 'Newly added'],
] as const;

const TrendingStrip = ({ items, mode, onModeChange }: TrendingStripProps) => (
    <div className="card bg-base-100 shadow-sm">
        <div className="card-body gap-3 p-[clamp(1rem,4vw,1.25rem)]">
            <div className="flex items-center justify-between gap-2 flex-wrap">
                <div className="flex flex-wrap items-center gap-2">
                    <h2 className="card-title text-lg leading-tight m-0">
                        {mode === 'trending' ? 'Trending this week' : 'Newly added'}
                    </h2>
                    <span className="badge border-base-300 bg-base-300 text-xs">Mock data</span>
                </div>
                <div className="flex flex-wrap gap-1" role="group" aria-label="Featured list">
                    {MODES.map(([key, label]) => (
                        <button
                            key={key}
                            type="button"
                            onClick={() => onModeChange(key)}
                            aria-pressed={mode === key}
                            className={`btn btn-sm [--size:2.25rem] ${mode === key ? 'btn-secondary' : 'btn-ghost'}`}
                        >
                            {label}
                        </button>
                    ))}
                </div>
            </div>
            <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,17rem),1fr))] gap-3">
                {items.map((item) => (
                    <Link
                        key={item.id}
                        to={`/beers/${item.id}`}
                        className="card-link flex min-w-0 items-center gap-2 rounded-[0.625rem] bg-base-200 p-2"
                    >
                        <SrmSwatch srm={item.srm} size="xs" />
                        <span className="flex flex-col min-w-0">
                            <span className="text-sm font-bold line-clamp-2">{item.name}</span>
                            <span className="text-sm text-base-content/70 truncate">
                                {item.brewery}
                            </span>
                            <span className="text-xs text-base-content/70 tabular-nums">
                                {item.metricLabel}
                            </span>
                        </span>
                    </Link>
                ))}
            </div>
        </div>
    </div>
);

export default TrendingStrip;
