import { useMemo, useState } from 'react';
import { data, useSearchParams } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { showSuccessToast } from '../../../components/ui/toast/toast';
import { getOptionalAuth, setCookieHeaders } from '../../auth/auth.server';
import { requireLoggedIn } from '../utils/require-logged-in';
import { FILLER_BEERS, getBeerFamily } from '../utils/filler-beers';
import { MAX_SRM } from '../utils/srm-colour';
import TrendingStrip, { type TrendingStripItem } from '../components/beers/TrendingStrip';
import QuickFilterPills from '../components/beers/QuickFilterPills';
import FiltersPanel from '../components/beers/FiltersPanel';
import SearchSortToolbar from '../components/beers/SearchSortToolbar';
import BeerGrid from '../components/beers/BeerGrid';
import { PRESETS, type PresetId } from '../components/beers/presets';
import type { BeerListItem, SortKey } from '../components/beers/types';
import type { Route } from './+types/beers';

export const meta = ({}: Route.MetaArgs) => [
    { title: 'Beers | The Biergarten App' },
    {
        name: 'description',
        content: 'Explore the beers poured by Biergarten partner breweries.',
    },
];

export const loader = async ({ request }: Route.LoaderArgs) => {
    const { auth, setCookie } = await getOptionalAuth(request);
    return data({ loggedIn: auth !== null }, setCookieHeaders(setCookie));
};

const ALL_BEERS: BeerListItem[] = FILLER_BEERS.map((beer) => ({
    id: beer.id,
    name: beer.name,
    brewery: beer.brewery,
    style: beer.style,
    family: getBeerFamily(beer.style),
    abv: beer.abv,
    ibu: beer.ibu,
    srm: beer.srm,
    avgRating: beer.avgRating,
    ratingCount: beer.ratingCount,
    addedDaysAgo: beer.addedDaysAgo,
    weeklyCheckIns: beer.weeklyCheckIns,
}));

const FAMILIES = [...new Set(ALL_BEERS.map((b) => b.family))].sort();
const BREWERIES = [...new Set(ALL_BEERS.map((b) => b.brewery))].sort();

const ABV_BOUNDS: [number, number] = [0, 12];
const IBU_BOUNDS: [number, number] = [0, 120];
const SRM_BOUNDS: [number, number] = [1, MAX_SRM];

const metaFor = (beer: BeerListItem, strip: 'trending' | 'newly-added') =>
    strip === 'trending'
        ? `${beer.weeklyCheckIns} check-ins this week`
        : beer.addedDaysAgo === 1
          ? 'Added yesterday'
          : `Added ${beer.addedDaysAgo} days ago`;

const SORT_COMPARATORS: Record<SortKey, (a: BeerListItem, b: BeerListItem) => number> = {
    rated: (a, b) => b.avgRating - a.avgRating || b.ratingCount - a.ratingCount,
    checkins: (a, b) => b.ratingCount - a.ratingCount,
    trending: (a, b) => b.weeklyCheckIns - a.weeklyCheckIns,
    newest: (a, b) => a.addedDaysAgo - b.addedDaysAgo,
    abv: (a, b) => b.abv - a.abv,
    ibu: (a, b) => b.ibu - a.ibu,
    name: (a, b) => a.name.localeCompare(b.name),
};

const toggleInSet =
    <T,>(setter: (updater: (prev: Set<T>) => Set<T>) => void) =>
    (value: T) =>
        setter((prev) => {
            const next = new Set(prev);
            if (next.has(value)) {
                next.delete(value);
            } else {
                next.add(value);
            }
            return next;
        });

const Beers = ({ loaderData }: Route.ComponentProps) => {
    const { loggedIn } = loaderData;
    const [searchParams] = useSearchParams();

    const [query, setQuery] = useState('');
    const [activeFamilies, setActiveFamilies] = useState<Set<string>>(() => {
        const family = searchParams.get('family');
        return family ? new Set([family]) : new Set();
    });
    const [brewery, setBrewery] = useState('');
    const [abvRange, setAbvRange] = useState<[number, number]>(ABV_BOUNDS);
    const [ibuRange, setIbuRange] = useState<[number, number]>(IBU_BOUNDS);
    const [srmRange, setSrmRange] = useState<[number, number]>(SRM_BOUNDS);
    const [activePresets, setActivePresets] = useState<Set<PresetId>>(new Set());
    const [sort, setSort] = useState<SortKey>('rated');
    const [stripMode, setStripMode] = useState<'trending' | 'newly-added'>('trending');
    const [wantToTryIds, setWantToTryIds] = useState<Set<string>>(new Set());

    const filteredSorted = useMemo(() => {
        const q = query.trim().toLowerCase();
        const comparator = SORT_COMPARATORS[sort];
        const presetIds = [...activePresets];

        return ALL_BEERS.filter(
            (beer) =>
                (!q ||
                    `${beer.name} ${beer.brewery} ${beer.style} ${beer.family}`
                        .toLowerCase()
                        .includes(q)) &&
                (activeFamilies.size === 0 || activeFamilies.has(beer.family)) &&
                (!brewery || beer.brewery === brewery) &&
                beer.abv >= abvRange[0] &&
                beer.abv <= abvRange[1] &&
                beer.ibu >= ibuRange[0] &&
                beer.ibu <= ibuRange[1] &&
                beer.srm >= srmRange[0] &&
                beer.srm <= srmRange[1] &&
                presetIds.every((presetId) => PRESETS[presetId].test(beer)),
        ).sort(comparator);
    }, [query, activeFamilies, brewery, abvRange, ibuRange, srmRange, activePresets, sort]);

    const stripItems: TrendingStripItem[] = useMemo(() => {
        const sorted = [...ALL_BEERS].sort((a, b) =>
            stripMode === 'trending'
                ? b.weeklyCheckIns - a.weeklyCheckIns
                : a.addedDaysAgo - b.addedDaysAgo,
        );
        return sorted.slice(0, 4).map((beer) => ({
            id: beer.id,
            name: beer.name,
            brewery: beer.brewery,
            srm: beer.srm,
            metricLabel: metaFor(beer, stripMode),
        }));
    }, [stripMode]);

    const handleTogglePreset = toggleInSet(setActivePresets);
    const handleToggleFamily = toggleInSet(setActiveFamilies);

    const handleClearFilters = () => {
        setQuery('');
        setActiveFamilies(new Set());
        setBrewery('');
        setAbvRange(ABV_BOUNDS);
        setIbuRange(IBU_BOUNDS);
        setSrmRange(SRM_BOUNDS);
        setActivePresets(new Set());
    };

    const handleToggleWantToTry = (id: string) => {
        if (!requireLoggedIn(loggedIn, 'Sign in to save beers to your want-to-try list.')) return;
        setWantToTryIds((prev) => {
            const next = new Set(prev);
            const willAdd = !next.has(id);
            if (willAdd) {
                next.add(id);
            } else {
                next.delete(id);
            }
            showSuccessToast(
                willAdd ? 'Added to your want-to-try list.' : 'Removed from your list.',
            );
            return next;
        });
    };

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="mx-auto max-w-7xl px-5 pt-6 sm:pt-10 pb-16">
                <header className="flex justify-between items-end gap-4 flex-wrap pb-4">
                    <div>
                        <h1 className="font-serif text-4xl sm:text-5xl font-bold leading-tight mb-1">
                            Beers
                        </h1>
                        <p className="text-base-content/70 m-0">
                            {ALL_BEERS.length} beers from {BREWERIES.length} breweries
                        </p>
                    </div>
                </header>

                <div className="mb-4">
                    <TrendingStrip
                        items={stripItems}
                        mode={stripMode}
                        onModeChange={setStripMode}
                    />
                </div>

                <div className="mb-4">
                    <QuickFilterPills
                        activePresetIds={activePresets}
                        onTogglePreset={handleTogglePreset}
                    />
                </div>

                <div className="grid grid-cols-1 lg:grid-cols-[260px_1fr] gap-4 items-start">
                    <FiltersPanel
                        families={FAMILIES}
                        activeFamilies={activeFamilies}
                        onToggleFamily={handleToggleFamily}
                        breweries={BREWERIES}
                        brewery={brewery}
                        onBreweryChange={setBrewery}
                        abv={abvRange}
                        abvBounds={ABV_BOUNDS}
                        onAbvChange={setAbvRange}
                        ibu={ibuRange}
                        ibuBounds={IBU_BOUNDS}
                        onIbuChange={setIbuRange}
                        srm={srmRange}
                        srmBounds={SRM_BOUNDS}
                        onSrmChange={setSrmRange}
                        onClear={handleClearFilters}
                    />

                    <div className="min-w-0">
                        <SearchSortToolbar
                            query={query}
                            onQueryChange={setQuery}
                            sort={sort}
                            onSortChange={setSort}
                            resultCount={filteredSorted.length}
                            totalCount={ALL_BEERS.length}
                        />
                        <BeerGrid
                            beers={filteredSorted}
                            wantToTryIds={wantToTryIds}
                            onToggleWantToTry={handleToggleWantToTry}
                            onClearFilters={handleClearFilters}
                        />
                    </div>
                </div>
            </div>
        </div>
    );
};

export default Beers;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
