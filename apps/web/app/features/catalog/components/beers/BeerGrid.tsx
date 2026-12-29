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
    /** More pages exist, so filters have only searched the loaded beers. */
    hasMore?: boolean;
}

const BeerGrid = ({
    beers,
    wantToTryIds,
    onToggleWantToTry,
    onClearFilters,
    emptyState,
    hasMore = false,
}: BeerGridProps) => {
    if (beers.length === 0) {
        return (
            <div className="card bg-base-100 shadow-sm">
                <div className="card-body items-center text-center gap-3 py-12">
                    {emptyState ?? (
                        <p className="m-0">
                            <span className="font-bold">
                                {hasMore
                                    ? 'No loaded beers match these filters.'
                                    : 'No beers match these filters.'}
                            </span>
                            <br />
                            {hasMore
                                ? 'Load more beers, widen the ranges or remove a style.'
                                : 'Widen the ranges or remove a style to see more.'}
                        </p>
                    )}
                    {onClearFilters && (
                        <button
                            type="button"
                            onClick={onClearFilters}
                            className="btn btn-sm [--size:2.25rem]"
                        >
                            Clear all filters
                        </button>
                    )}
                </div>
            </div>
        );
    }

    return (
        <ul className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,17rem),1fr))] gap-3 list-none p-0 m-0 tablet:max-lg:grid-cols-2">
            {beers.map((beer) => (
                <li key={beer.id} className="min-w-0">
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
