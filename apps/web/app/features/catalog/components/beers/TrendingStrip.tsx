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

const TrendingStrip = ({ items, mode, onModeChange }: TrendingStripProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-4">
            <div className="flex items-center justify-between gap-3 flex-wrap">
                <h2 className="card-title text-lg m-0">
                    {mode === 'trending' ? 'Trending this week' : 'Newly added'}
                    <span className="badge border-base-300 bg-base-300 badge-sm font-normal">
                        Mock data
                    </span>
                </h2>
                <div className="join" role="group" aria-label="Featured list">
                    <button
                        type="button"
                        onClick={() => onModeChange('trending')}
                        aria-pressed={mode === 'trending'}
                        className={`btn btn-sm join-item ${mode === 'trending' ? 'btn-active' : ''}`}
                    >
                        Trending
                    </button>
                    <button
                        type="button"
                        onClick={() => onModeChange('newly-added')}
                        aria-pressed={mode === 'newly-added'}
                        className={`btn btn-sm join-item ${mode === 'newly-added' ? 'btn-active' : ''}`}
                    >
                        Newly added
                    </button>
                </div>
            </div>
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
                {items.map((item) => (
                    <Link
                        key={item.id}
                        to={`/beers/${item.id}`}
                        className="flex items-center gap-3 rounded-field border border-base-content/10 p-3 hover:border-base-content/30 transition-colors"
                    >
                        <SrmSwatch srm={item.srm} size="sm" className="h-10 w-10" />
                        <span className="flex flex-col min-w-0">
                            <span className="font-serif font-bold leading-tight truncate">
                                {item.name}
                            </span>
                            <span className="text-xs text-base-content/70 truncate">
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
