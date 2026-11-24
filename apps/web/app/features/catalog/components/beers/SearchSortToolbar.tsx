import { SORTS, type SortKey } from './types';

interface SearchSortToolbarProps {
    query: string;
    onQueryChange: (query: string) => void;
    sort: SortKey;
    onSortChange: (sort: SortKey) => void;
    resultCount: number;
    totalCount: number;
}

const SearchSortToolbar = ({
    query,
    onQueryChange,
    sort,
    onSortChange,
    resultCount,
    totalCount,
}: SearchSortToolbarProps) => (
    <div className="flex flex-col gap-2 mb-4">
        <div className="flex flex-wrap gap-3 items-center">
            <div className="flex-1 min-w-60">
                <label htmlFor="beer-search" className="sr-only">
                    Search beers
                </label>
                <input
                    id="beer-search"
                    type="search"
                    placeholder="Search by beer, brewery or style"
                    value={query}
                    onChange={(e) => onQueryChange(e.target.value)}
                    className="input input-sm w-full"
                />
            </div>
            <label htmlFor="beer-sort" className="sr-only">
                Sort by
            </label>
            <select
                id="beer-sort"
                value={sort}
                onChange={(e) => onSortChange(e.target.value as SortKey)}
                className="select select-sm"
            >
                {(Object.entries(SORTS) as [SortKey, string][]).map(([key, label]) => (
                    <option key={key} value={key}>
                        {label}
                    </option>
                ))}
            </select>
        </div>
        <p className="text-sm text-base-content/70 m-0" role="status" aria-live="polite">
            {resultCount} of {totalCount} beers
        </p>
    </div>
);

export default SearchSortToolbar;
