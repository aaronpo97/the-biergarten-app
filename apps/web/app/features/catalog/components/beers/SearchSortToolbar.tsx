import type { Ref } from 'react';
import { SORTS, type SortKey } from './types';

interface SearchSortToolbarProps {
    query: string;
    onQueryChange: (query: string) => void;
    sort: SortKey;
    onSortChange: (sort: SortKey) => void;
    resultCount: number;
    totalCount: number;
    /** Lets the page move focus to the result count. */
    countRef?: Ref<HTMLParagraphElement>;
}

const SearchSortToolbar = ({
    query,
    onQueryChange,
    sort,
    onSortChange,
    resultCount,
    totalCount,
    countRef,
}: SearchSortToolbarProps) => (
    <div className="flex flex-col gap-3">
        <div className="flex flex-wrap gap-3 tablet:max-lg:flex-nowrap">
            <div className="min-w-0 flex-[999_1_min(100%,480px)] tablet:max-lg:flex-[1_1_0]">
                <label htmlFor="beer-search" className="sr-only">
                    Search beers
                </label>
                <input
                    id="beer-search"
                    type="search"
                    placeholder="Search by beer, brewery or style"
                    value={query}
                    onChange={(e) => onQueryChange(e.target.value)}
                    className="input w-full text-sm [--size:2.25rem]"
                />
            </div>
            <label htmlFor="beer-sort" className="sr-only">
                Sort by
            </label>
            <select
                id="beer-sort"
                value={sort}
                onChange={(e) => onSortChange(e.target.value as SortKey)}
                className="select select-primary w-auto min-w-0 flex-[1_1_220px] rounded-field! text-sm font-semibold text-primary [--size:2.25rem] tablet:max-lg:flex-none [&>option]:text-base-content"
            >
                {(Object.entries(SORTS) as [SortKey, string][]).map(([key, label]) => (
                    <option key={key} value={key}>
                        {label}
                    </option>
                ))}
            </select>
        </div>
        <p
            ref={countRef}
            tabIndex={-1}
            className="text-xs text-base-content/70 m-0"
            role="status"
            aria-live="polite"
        >
            {resultCount} of {totalCount} beers
        </p>
    </div>
);

export default SearchSortToolbar;
