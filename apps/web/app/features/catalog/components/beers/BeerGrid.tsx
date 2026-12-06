import type { ReactNode } from 'react';
import BeerCard from './BeerCard';
import type { BeerListItem } from './types';

interface BeerGridProps {
    beers: BeerListItem[];
    wantToTryIds: Set<string>;
    onToggleWantToTry: (id: string) => void;
    /** Shows a "Clear all filters" button in the empty state when given. */
    onClearFilters?: () => void;
    /** Replaces the default "no beers match these filters" empty state. */
    emptyState?: ReactNode;
}

const BeerGrid = ({
    beers,
    wantToTryIds,
    onToggleWantToTry,
    onClearFilters,
    emptyState,
}: BeerGridProps) => {
    if (beers.length === 0) {
        return (
            <div className="card bg-base-100 shadow">
                <div className="card-body items-center text-center gap-3 py-12">
                    {emptyState ?? (
                        <p className="m-0">
                            <span className="font-bold">No beers match these filters.</span>
                            <br />
                            Widen the ranges or remove a style to see more.
                        </p>
                    )}
                    {onClearFilters && (
                        <button type="button" onClick={onClearFilters} className="btn btn-sm">
                            Clear all filters
                        </button>
                    )}
                </div>
            </div>
        );
    }

    return (
        <ul className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4 list-none p-0 m-0">
            {beers.map((beer) => (
                <li key={beer.id}>
                    <BeerCard
                        beer={beer}
                        wantToTry={wantToTryIds.has(beer.id)}
                        onToggleWantToTry={onToggleWantToTry}
                    />
                </li>
            ))}
        </ul>
    );
};

export default BeerGrid;
