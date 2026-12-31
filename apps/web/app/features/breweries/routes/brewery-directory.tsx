import { Link } from 'react-router';
import { NavArrowLeft } from 'iconoir-react';
import EmptyState from '../../../components/ui/EmptyState';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import BreweryCard from '../components/directory/BreweryCard';
import ClientOnlyMap from '../components/shared/ClientOnlyMap';
import { getBreweries, getBreweryLocations, type SimplifiedBrewery } from '../breweries.server';
import type { Route } from './+types/brewery-directory';
import { lazy, Suspense, useEffect, useMemo, useRef, useState } from 'react';
import { useFetcher } from 'react-router';
import type { BreweryMapPin } from '../components/directory/BreweryMap';

const PAGE_SIZE = 12;
const MAP_BOX_CLASS =
    'aspect-2/1 overflow-hidden rounded-box shadow max-tablet:aspect-4/3 lg:sticky lg:top-20 lg:order-2 lg:aspect-auto lg:h-[min(460px,calc(100vh-96px))]';
const MAP_PLACEHOLDER_CLASS = 'skeleton h-full w-full rounded-box';
const LIST_CLASS =
    'card m-0 grid list-none grid-cols-1 content-start bg-base-100 p-0 shadow tablet:max-lg:grid-cols-2 lg:order-1';

export const meta = ({}: Route.MetaArgs) => {
    return [
        { title: 'Brewery Directory | The Biergarten App' },
        {
            name: 'description',
            content:
                'Browse the full directory of breweries on The Biergarten App, with a map of where to find them.',
        },
    ];
};

export const loader = async ({ request }: Route.LoaderArgs) => {
    const url = new URL(request.url);
    const limitParam = url.searchParams.get('limit');
    const limit =
        limitParam !== null && !Number.isNaN(Number(limitParam)) ? Number(limitParam) : PAGE_SIZE;
    const offset = Number(url.searchParams.get('offset')) || 0;

    // Locations back the map pins, which only need to be fetched once for the
    // first page; later infinite-scroll pages only need more brewery cards.
    const [breweries, locations] = await Promise.all([
        getBreweries(limit, offset),
        offset === 0 ? getBreweryLocations() : Promise.resolve(undefined),
    ]);

    return { breweries, locations, limit, offset };
};

const BreweryMap = lazy(() => import('../components/directory/BreweryMap'));

const toPins = (breweries: SimplifiedBrewery[]): BreweryMapPin[] =>
    breweries
        .filter((brewery) => brewery.location?.coordinates)
        .map((brewery) => ({
            id: brewery.breweryPostId,
            name: brewery.breweryName,
            latitude: brewery.location!.coordinates!.latitude,
            longitude: brewery.location!.coordinates!.longitude,
            location: brewery.location,
        }));

const Breweries = ({ loaderData }: Route.ComponentProps) => {
    const [allBreweries, setAllBreweries] = useState(loaderData.breweries);
    const [hasMore, setHasMore] = useState(loaderData.breweries.length === loaderData.limit);
    const [loadedPage, setLoadedPage] = useState<typeof loaderData | undefined>(undefined);
    const fetcher = useFetcher<typeof loader>();
    const sentinelRef = useRef<HTMLDivElement>(null);
    const mapRef = useRef<HTMLDivElement>(null);
    const [selection, setSelection] = useState<{ id: string; request: number } | null>(null);
    const selectedId = selection?.id ?? null;
    const select = (id: string) =>
        setSelection((previous) => ({ id, request: (previous?.request ?? 0) + 1 }));

    if (fetcher.data && fetcher.data !== loadedPage) {
        setLoadedPage(fetcher.data);
        setAllBreweries((prev) => [...prev, ...fetcher.data!.breweries]);
        setHasMore(fetcher.data.breweries.length === PAGE_SIZE);
    }

    useEffect(() => {
        const sentinel = sentinelRef.current;
        if (!sentinel || !hasMore) return;

        const observer = new IntersectionObserver((entries) => {
            if (entries[0]?.isIntersecting && fetcher.state === 'idle') {
                fetcher.load(
                    `/breweries/directory?limit=${PAGE_SIZE}&offset=${allBreweries.length}`,
                );
            }
        });

        observer.observe(sentinel);
        return () => observer.disconnect();
    }, [hasMore, allBreweries.length, fetcher]);

    const pins = useMemo(() => toPins(loaderData.locations ?? []), [loaderData.locations]);

    const numbers = useMemo(
        () => new Map(allBreweries.map((brewery, index) => [brewery.breweryPostId, index + 1])),
        [allBreweries],
    );

    const showOnMap = (id: string) => {
        select(id);
        mapRef.current?.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
    };

    const showInList = (id: string) => {
        select(id);
        document
            .getElementById(`brewery-row-${id}`)
            ?.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
    };

    return (
        <div className="flex-1 bg-base-200 px-[clamp(16px,2.6vw,20px)] pt-[clamp(20px,4vw,32px)] pb-[clamp(40px,8vw,64px)] text-base-content tablet:max-lg:px-8">
            <div className="mx-auto flex max-w-308 flex-col gap-6">
                <Link
                    to="/breweries"
                    className="btn btn-sm control-compact gap-1.5 self-start border-base-300 bg-base-300 pl-2"
                >
                    <NavArrowLeft aria-hidden="true" className="size-4" strokeWidth={2.5} />
                    Back to breweries
                </Link>
                <div className="flex flex-col gap-2">
                    <h1 className="mb-1 font-serif text-page">Full brewery directory</h1>
                    <p className="m-0 text-base-content/70">
                        All of our partner breweries, newest first.
                    </p>
                </div>

                <div className="flex flex-col gap-4 lg:grid lg:grid-cols-[minmax(0,5fr)_minmax(0,7fr)] lg:items-start">
                    <div ref={mapRef} className={`scroll-mt-20 ${MAP_BOX_CLASS}`}>
                        <ClientOnlyMap
                            placeholderClassName={MAP_PLACEHOLDER_CLASS}
                            render={() => (
                                <Suspense fallback={<div className={MAP_PLACEHOLDER_CLASS} />}>
                                    <BreweryMap
                                        breweries={pins}
                                        numbers={numbers}
                                        selectedId={selectedId}
                                        selectionRequest={selection?.request}
                                        onSelect={showInList}
                                    />
                                </Suspense>
                            )}
                        />
                    </div>

                    {allBreweries.length === 0 ? (
                        <div className="lg:order-1">
                            <EmptyState>No breweries found yet.</EmptyState>
                        </div>
                    ) : (
                        <ol aria-label="Breweries, newest first" className={LIST_CLASS}>
                            {allBreweries.map((brewery, index) => (
                                <BreweryCard
                                    key={brewery.breweryPostId}
                                    brewery={brewery}
                                    number={index + 1}
                                    selected={brewery.breweryPostId === selectedId}
                                    onShowOnMap={showOnMap}
                                />
                            ))}
                            {fetcher.state !== 'idle' &&
                                Array.from({ length: PAGE_SIZE }).map((_, index) => (
                                    <li key={index} aria-hidden="true" className="px-4 py-5">
                                        <div className="skeleton h-32 w-full rounded-box" />
                                    </li>
                                ))}
                        </ol>
                    )}
                </div>

                {hasMore && <div ref={sentinelRef} className="h-1" />}
            </div>
        </div>
    );
};

export default Breweries;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
