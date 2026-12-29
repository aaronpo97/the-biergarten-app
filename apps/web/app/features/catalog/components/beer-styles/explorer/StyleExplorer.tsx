import { useMemo, useState } from 'react';
import { useSearchParams } from 'react-router';
import useDebouncedValue from '../../../../../hooks/useDebouncedValue';
import {
    BEER_STYLE_FAMILIES,
    type BeerStyleFamily,
    type FillerBeerStyle,
} from '../../../utils/filler-beer-styles';
import { COLOUR_BANDS, colourBandFor } from '../../../utils/srm-colour';
import { midSrm } from '../../../utils/style-lookup';
import {
    BITTERNESS_BUCKETS,
    STRENGTH_BUCKETS,
    bitternessBucketFor,
    strengthBucketFor,
} from '../../../utils/style-taste';
import StyleFilters, { type ActiveFilterChip, type StyleSortId } from './StyleFilters';
import StyleGrid, { PAGE_SIZE } from './StyleGrid';
import StyleMatchmaker, { type MatchmakerChoice } from './StyleMatchmaker';

const SEARCH_DEBOUNCE_MS = 200;

const NO_CHOICE: MatchmakerChoice = { colour: 'any', bitterness: 'any', strength: 'any' };

interface StyleExplorerProps {
    styles: FillerBeerStyle[];
    totals: Record<string, number>;
}

const StyleExplorer = ({ styles, totals }: StyleExplorerProps) => {
    const [searchParams, setSearchParams] = useSearchParams();
    const requestedFamily = searchParams.get('family');

    const [query, setQuery] = useState('');
    const family = BEER_STYLE_FAMILIES.find((option) => option === requestedFamily) ?? 'all';
    const setFamily = (next: BeerStyleFamily | 'all') => {
        setSearchParams(
            (prev) => {
                const params = new URLSearchParams(prev);
                if (next === 'all') {
                    params.delete('family');
                } else {
                    params.set('family', next);
                }
                return params;
            },
            { replace: true },
        );
    };
    const [sort, setSort] = useState<StyleSortId>('name');
    const [choice, setChoice] = useState<MatchmakerChoice>(NO_CHOICE);

    const debouncedQuery = useDebouncedValue(query.trim().toLowerCase(), SEARCH_DEBOUNCE_MS);

    const matches = useMemo(() => {
        const filtered = styles.filter((style) => {
            if (family !== 'all' && style.family !== family) return false;
            if (
                choice.colour !== 'any' &&
                colourBandFor(style.minSrm, style.maxSrm) !== choice.colour
            )
                return false;
            if (choice.bitterness !== 'any' && bitternessBucketFor(style) !== choice.bitterness)
                return false;
            if (choice.strength !== 'any' && strengthBucketFor(style) !== choice.strength)
                return false;
            if (debouncedQuery === '') return true;

            return (
                style.name.toLowerCase().includes(debouncedQuery) ||
                style.description.toLowerCase().includes(debouncedQuery)
            );
        });

        const sorters: Record<StyleSortId, (a: FillerBeerStyle, b: FillerBeerStyle) => number> = {
            name: (a, b) => a.name.localeCompare(b.name),
            listings: (a, b) => (totals[b.slug] ?? 0) - (totals[a.slug] ?? 0),
            colour: (a, b) => midSrm(a) - midSrm(b),
            abv: (a, b) => b.maxAbv - a.maxAbv,
        };

        return [...filtered].sort(sorters[sort]);
    }, [styles, family, choice, debouncedQuery, sort, totals]);

    // Reset during render (not in an effect) so paging doesn't flash the old length
    // for one frame when the filters change.
    const filterKey = `${debouncedQuery}|${family}|${choice.colour}|${choice.bitterness}|${choice.strength}`;
    const [visibleCount, setVisibleCount] = useState(PAGE_SIZE);
    const [renderedKey, setRenderedKey] = useState(filterKey);
    if (renderedKey !== filterKey) {
        setRenderedKey(filterKey);
        setVisibleCount(PAGE_SIZE);
    }

    const clearAll = () => {
        setQuery('');
        setFamily('all');
        setChoice(NO_CHOICE);
    };

    const chips: ActiveFilterChip[] = [];
    if (query.trim() !== '') {
        chips.push({ id: 'query', label: `“${query.trim()}”`, onClear: () => setQuery('') });
    }
    if (family !== 'all') {
        chips.push({ id: 'family', label: family, onClear: () => setFamily('all') });
    }
    if (choice.colour !== 'any') {
        const band = COLOUR_BANDS.find((option) => option.id === choice.colour);
        chips.push({
            id: 'colour',
            label: band?.label ?? 'Colour',
            onClear: () => setChoice({ ...choice, colour: 'any' }),
        });
    }
    if (choice.bitterness !== 'any') {
        const bucket = BITTERNESS_BUCKETS.find((option) => option.id === choice.bitterness);
        chips.push({
            id: 'bitterness',
            label: bucket?.label ?? 'Bitterness',
            onClear: () => setChoice({ ...choice, bitterness: 'any' }),
        });
    }
    if (choice.strength !== 'any') {
        const bucket = STRENGTH_BUCKETS.find((option) => option.id === choice.strength);
        chips.push({
            id: 'strength',
            label: bucket?.label ?? 'Strength',
            onClear: () => setChoice({ ...choice, strength: 'any' }),
        });
    }

    return (
        <section id="style-explorer" className="mx-auto max-w-7xl px-5 pt-11">
            <div className="mb-3.5 flex flex-wrap items-baseline justify-between gap-x-4 gap-y-2">
                <h2 className="m-0 font-serif text-section">Every style</h2>
                <p className="m-0 text-sm text-base-content/70">
                    Narrow by taste, family, or anything in a description
                </p>
            </div>

            <div className="grid items-start gap-5 lg:grid-cols-[22rem_1fr]">
                <div className="lg:sticky lg:top-5">
                    <StyleMatchmaker
                        choice={choice}
                        onChange={setChoice}
                        matchCount={matches.length}
                    />
                </div>

                <div className="flex flex-col gap-4">
                    <StyleFilters
                        query={query}
                        onQueryChange={setQuery}
                        family={family}
                        onFamilyChange={setFamily}
                        sort={sort}
                        onSortChange={setSort}
                        chips={chips}
                        onClearAll={clearAll}
                        resultCount={matches.length}
                        totalCount={styles.length}
                    />
                    <StyleGrid
                        styles={matches}
                        totals={totals}
                        visibleCount={visibleCount}
                        onShowMore={() => setVisibleCount((count) => count + PAGE_SIZE)}
                        onClearFilters={clearAll}
                    />
                </div>
            </div>
        </section>
    );
};

export default StyleExplorer;
