import { Search, Xmark } from 'iconoir-react';
import { BEER_STYLE_FAMILIES, type BeerStyleFamily } from '../../../utils/filler-beer-styles';

export const STYLE_SORTS = [
    { id: 'name', label: 'Name, A to Z' },
    { id: 'listings', label: 'Most listed' },
    { id: 'colour', label: 'Palest first' },
    { id: 'abv', label: 'Strongest first' },
] as const;

export type StyleSortId = (typeof STYLE_SORTS)[number]['id'];

export interface ActiveFilterChip {
    id: string;
    label: string;
    onClear: () => void;
}

interface StyleFiltersProps {
    query: string;
    onQueryChange: (query: string) => void;
    family: BeerStyleFamily | 'all';
    onFamilyChange: (family: BeerStyleFamily | 'all') => void;
    sort: StyleSortId;
    onSortChange: (sort: StyleSortId) => void;
    chips: ActiveFilterChip[];
    onClearAll: () => void;
    resultCount: number;
    totalCount: number;
}

const StyleFilters = ({
    query,
    onQueryChange,
    family,
    onFamilyChange,
    sort,
    onSortChange,
    chips,
    onClearAll,
    resultCount,
    totalCount,
}: StyleFiltersProps) => (
    <div className="flex flex-col gap-3">
        <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-[1fr_14rem_14rem]">
            <div className="space-y-1">
                <label
                    htmlFor="style-search"
                    className="label text-sm font-semibold text-base-content"
                >
                    Search styles
                </label>
                <label className="input w-full">
                    <Search className="h-4 w-4 opacity-70" aria-hidden="true" />
                    <input
                        id="style-search"
                        type="search"
                        value={query}
                        onChange={(event) => onQueryChange(event.target.value)}
                        placeholder="Stout, Belgian, smoked"
                    />
                </label>
            </div>

            <div className="space-y-1">
                <label
                    htmlFor="style-family"
                    className="label text-sm font-semibold text-base-content"
                >
                    Family
                </label>
                <select
                    id="style-family"
                    className="select w-full"
                    value={family}
                    onChange={(event) =>
                        onFamilyChange(event.target.value as BeerStyleFamily | 'all')
                    }
                >
                    <option value="all">Every family</option>
                    {BEER_STYLE_FAMILIES.map((option) => (
                        <option key={option} value={option}>
                            {option}
                        </option>
                    ))}
                </select>
            </div>

            <div className="space-y-1">
                <label
                    htmlFor="style-sort"
                    className="label text-sm font-semibold text-base-content"
                >
                    Sort
                </label>
                <select
                    id="style-sort"
                    className="select w-full"
                    value={sort}
                    onChange={(event) => onSortChange(event.target.value as StyleSortId)}
                >
                    {STYLE_SORTS.map((option) => (
                        <option key={option.id} value={option.id}>
                            {option.label}
                        </option>
                    ))}
                </select>
            </div>
        </div>

        <div className="flex flex-wrap items-center gap-2">
            <p
                aria-live="polite"
                className="m-0 grow text-sm font-semibold text-base-content tabular-nums"
            >
                {resultCount} of {totalCount} styles
            </p>
            {chips.map((chip) => (
                <button
                    key={chip.id}
                    type="button"
                    onClick={chip.onClear}
                    className="btn btn-xs btn-soft"
                >
                    {chip.label}
                    <Xmark className="h-3.5 w-3.5" aria-hidden="true" />
                    <span className="sr-only">, clear this filter</span>
                </button>
            ))}
            {chips.length > 1 && (
                <button type="button" onClick={onClearAll} className="btn btn-xs btn-ghost">
                    Clear all
                </button>
            )}
        </div>
    </div>
);

export default StyleFilters;
