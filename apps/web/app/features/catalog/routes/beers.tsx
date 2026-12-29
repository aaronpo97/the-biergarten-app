import { useEffect, useMemo, useRef, useState } from 'react';
import { data, Link, useFetcher, useSearchParams } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { showSuccessToast } from '../../../components/ui/toast/toast';
import { getOptionalAuth, setCookieHeaders } from '../../auth/auth.server';
import { getBeers } from '../beers.server';
import { requireLoggedIn } from '../utils/require-logged-in';
import { getFillerStats } from '../utils/filler-beers';
import { MAX_SRM } from '../utils/srm-colour';
import TrendingStrip, { type TrendingStripItem } from '../components/beers/TrendingStrip';
import QuickFilterPills from '../components/beers/QuickFilterPills';
import FiltersPanel from '../components/beers/FiltersPanel';
import SearchSortToolbar from '../components/beers/SearchSortToolbar';
import BeerGrid from '../components/beers/BeerGrid';
import LoadMoreButton from '../components/beers/LoadMoreButton';
import { PRESETS, type PresetId } from '../components/beers/presets';
import type { BeerListItem, SortKey } from '../components/beers/types';
import type { Route } from './+types/beers';

const PAGE_SIZE = 24;
const DAY_MS = 24 * 60 * 60 * 1000;

/** A list beer with every field present: real API values plus filler (see BEER_HANDOFF.md). */
type ListBeer = BeerListItem & {
    family: string;
    srm: number;
    avgRating: number;
    addedDaysAgo: number;
    weeklyCheckIns: number;
};

export const meta = ({}: Route.MetaArgs) => [
    { title: 'Beers | The Biergarten App' },
    {
        name: 'description',
        content: 'Explore the beers poured by Biergarten partner breweries.',
    },
];

// The API has no filters, so the loader gets one page of beers and the browser filters and sorts
// the pages it has loaded. Server-side filters replace this when the API supports them
// (BEER_HANDOFF.md). The loader sends only the list fields to the browser.
export const loader = async ({ request }: Route.LoaderArgs) => {
    const offsetParam = new URL(request.url).searchParams.get('offset') ?? '0';
    const offset = Number(offsetParam);
    if (!Number.isInteger(offset) || offset < 0) {
        throw data(`Invalid offset "${offsetParam}".`, { status: 400 });
    }

    const [{ auth, setCookie }, beers] = await Promise.all([
        getOptionalAuth(request),
        getBeers({ limit: PAGE_SIZE, offset }),
    ]);
    const now = Date.now();

    const listBeers: ListBeer[] = beers.map((beer) => {
        const filler = getFillerStats(beer.beerPostId, beer.style.styleName);
        return {
            id: beer.beerPostId,
            name: beer.name,
            brewery: beer.brewery.breweryName,
            style: beer.style.styleName,
            family: filler.family,
            abv: beer.abv,
            ibu: beer.ibu,
            srm: filler.srm,
            avgRating: filler.avgRating,
            ratingCount: filler.ratingCount,
            addedDaysAgo: Math.max(0, Math.floor((now - Date.parse(beer.createdAt)) / DAY_MS)),
            weeklyCheckIns: filler.weeklyCheckIns,
        };
    });

    return data(
        { beers: listBeers, hasMore: beers.length === PAGE_SIZE, loggedIn: auth !== null },
        setCookieHeaders(setCookie),
    );
};

const IBU_BOUNDS: [number, number] = [0, 120];
const SRM_BOUNDS: [number, number] = [1, MAX_SRM];
const DEFAULT_ABV_MAX = 12;

const addedLabel = (days: number) =>
    days === 0 ? 'Added today' : days === 1 ? 'Added yesterday' : `Added ${days} days ago`;

const metaFor = (beer: ListBeer, strip: 'trending' | 'newly-added') =>
    strip === 'trending'
        ? `${beer.weeklyCheckIns} check-ins this week`
        : addedLabel(beer.addedDaysAgo);

const SORT_COMPARATORS: Record<SortKey, (a: ListBeer, b: ListBeer) => number> = {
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
    const [searchParams, setSearchParams] = useSearchParams();
    const fetcher = useFetcher<typeof loader>();
    const countRef = useRef<HTMLParagraphElement>(null);
    const [allBeers, setAllBeers] = useState(loaderData.beers);
    const [hasMore, setHasMore] = useState(loaderData.hasMore);
    const [prevLoaderData, setPrevLoaderData] = useState(loaderData);
    const [loadedPage, setLoadedPage] = useState<typeof fetcher.data>(undefined);

    // A revalidation of the first page (for example, after a delete) starts the list again.
    if (prevLoaderData !== loaderData) {
        setPrevLoaderData(loaderData);
        setAllBeers(loaderData.beers);
        setHasMore(loaderData.hasMore);
    }

    if (fetcher.data && fetcher.data !== loadedPage) {
        setLoadedPage(fetcher.data);
        setAllBeers((prev) => [...prev, ...fetcher.data!.beers]);
        setHasMore(fetcher.data.hasMore);
    }

    const breweries = useMemo(
        () => [...new Set(allBeers.map((b) => b.brewery))].sort(),
        [allBeers],
    );
    // The API accepts ABV up to 67, so the slider grows to fit the strongest beer.
    const abvBounds = useMemo<[number, number]>(
        () => [0, Math.max(DEFAULT_ABV_MAX, Math.ceil(Math.max(0, ...allBeers.map((b) => b.abv))))],
        [allBeers],
    );

    const [query, setQuery] = useState('');
    const [activeFamilies, setActiveFamilies] = useState<Set<string>>(() => {
        const family = searchParams.get('family');
        return family ? new Set([family]) : new Set();
    });
    const [brewery, setBrewery] = useState('');
    // An active family (for example from ?family=) keeps its chip before its beers load.
    const families = useMemo(
        () => [...new Set([...allBeers.map((b) => b.family), ...activeFamilies])].sort(),
        [allBeers, activeFamilies],
    );
    // null follows abvBounds, which grow when a later page brings a stronger beer.
    const [abvSelection, setAbvSelection] = useState<[number, number] | null>(null);
    const abvRange = abvSelection ?? abvBounds;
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

        return allBeers
            .filter(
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
            )
            .sort(comparator);
    }, [
        allBeers,
        query,
        activeFamilies,
        brewery,
        abvRange,
        ibuRange,
        srmRange,
        activePresets,
        sort,
    ]);

    // The last page removes the "Load more" button, so focus moves from the body to the count.
    useEffect(() => {
        if (loadedPage && !loadedPage.hasMore && document.activeElement === document.body) {
            countRef.current?.focus();
        }
    }, [loadedPage]);

    const stripItems: TrendingStripItem[] = useMemo(() => {
        const sorted = [...allBeers].sort((a, b) =>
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
    }, [allBeers, stripMode]);

    // The beer detail page redirects here with ?deleted=1 after a delete. The ref stops a
    // second toast when React runs the effect twice in development.
    const deletedToastShown = useRef(false);
    useEffect(() => {
        if (searchParams.get('deleted') === '1' && !deletedToastShown.current) {
            deletedToastShown.current = true;
            showSuccessToast('Beer deleted.');
            setSearchParams({}, { replace: true });
        }
    }, [searchParams, setSearchParams]);

    const handleTogglePreset = toggleInSet(setActivePresets);
    const handleToggleFamily = toggleInSet(setActiveFamilies);

    const handleClearFilters = () => {
        setQuery('');
        setActiveFamilies(new Set());
        setBrewery('');
        setAbvSelection(null);
        setIbuRange(IBU_BOUNDS);
        setSrmRange(SRM_BOUNDS);
        setActivePresets(new Set());
    };

    // Want-to-try has no backend yet (BEER_HANDOFF.md), so the list lives in local state.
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
            <div className="mx-auto flex max-w-316 flex-col gap-4 px-[clamp(1rem,2.6vw,1.25rem)] pt-[clamp(1.25rem,4vw,2rem)] pb-[clamp(2.5rem,8vw,4rem)] tablet:max-lg:px-8">
                <header className="flex justify-between items-end gap-4 flex-wrap">
                    <div>
                        <h1 className="font-serif text-hero mb-2">Beers</h1>
                        <p className="text-sm text-base-content/70 m-0">
                            {hasMore
                                ? `${allBeers.length} beers loaded`
                                : `${allBeers.length} beers from ${breweries.length} breweries`}
                        </p>
                    </div>
                    {loggedIn && (
                        <Link to="/beers/new" className="btn btn-primary btn-sm [--size:2.25rem]">
                            Add a beer
                        </Link>
                    )}
                </header>

                {allBeers.length > 0 && (
                    <TrendingStrip
                        items={stripItems}
                        mode={stripMode}
                        onModeChange={setStripMode}
                    />
                )}

                <QuickFilterPills
                    activePresetIds={activePresets}
                    onTogglePreset={handleTogglePreset}
                />

                <div className="flex flex-wrap items-start gap-3">
                    <div className="min-w-0 flex-[1_1_250px]">
                        <FiltersPanel
                            families={families}
                            activeFamilies={activeFamilies}
                            onToggleFamily={handleToggleFamily}
                            breweries={breweries}
                            brewery={brewery}
                            onBreweryChange={setBrewery}
                            abv={abvRange}
                            abvBounds={abvBounds}
                            onAbvChange={setAbvSelection}
                            ibu={ibuRange}
                            ibuBounds={IBU_BOUNDS}
                            onIbuChange={setIbuRange}
                            srm={srmRange}
                            srmBounds={SRM_BOUNDS}
                            onSrmChange={setSrmRange}
                            onClear={handleClearFilters}
                        />
                    </div>

                    <div className="flex min-w-0 flex-[999_1_min(100%,480px)] flex-col gap-3 tablet:max-lg:basis-[min(100%,420px)]">
                        <SearchSortToolbar
                            query={query}
                            onQueryChange={setQuery}
                            sort={sort}
                            onSortChange={setSort}
                            resultCount={filteredSorted.length}
                            totalCount={allBeers.length}
                            countRef={countRef}
                        />
                        <BeerGrid
                            beers={filteredSorted}
                            hasMore={hasMore}
                            wantToTryIds={wantToTryIds}
                            onToggleWantToTry={handleToggleWantToTry}
                            onClearFilters={allBeers.length > 0 ? handleClearFilters : undefined}
                            emptyState={
                                allBeers.length === 0 ? (
                                    <p className="m-0">
                                        <span className="font-bold">No beers yet.</span>
                                        <br />
                                        Beers that breweries add show here.
                                    </p>
                                ) : undefined
                            }
                        />
                        {hasMore && (
                            <LoadMoreButton
                                loading={fetcher.state !== 'idle'}
                                onLoadMore={() => fetcher.load(`/beers?offset=${allBeers.length}`)}
                            />
                        )}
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
