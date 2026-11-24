import { Link } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import BreweryCard from '../components/directory/BreweryCard';
import ClientOnlyMap from '../components/shared/ClientOnlyMap';
import { getBreweries, getBreweryLocations, type SimplifiedBrewery } from '../breweries.server';
import type { Route } from './+types/brewery-directory';
import { lazy, Suspense, useEffect, useMemo, useRef, useState } from 'react';
import { useFetcher } from 'react-router';
import type { BreweryMapPin } from '../components/directory/BreweryMap';

const PAGE_SIZE = 12;
const MAP_PLACEHOLDER_CLASS = 'skeleton h-[28rem] md:h-[34rem] w-full rounded-box';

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

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="mx-auto max-w-7xl px-5 pt-6 sm:pt-10">
                <Link
                    to="/breweries"
                    className="link link-hover -ml-1 mb-2 inline-flex min-h-11 items-center px-1 text-sm text-base-content/70 sm:mb-4"
                >
                    &larr; Back to breweries
                </Link>
                <h1 className="font-serif text-4xl sm:text-5xl font-bold leading-tight mb-4">
                    Full brewery directory
                </h1>
                <p className="text-base-content/70 mb-6">
                    All of our partner breweries, newest first.
                </p>

                <ClientOnlyMap
                    placeholderClassName={MAP_PLACEHOLDER_CLASS}
                    render={() => (
                        <Suspense fallback={<div className={MAP_PLACEHOLDER_CLASS} />}>
                            <BreweryMap breweries={pins} />
                        </Suspense>
                    )}
                />

                {allBreweries.length === 0 ? (
                    <p className="text-center text-base-content/70 mt-12">
                        No breweries found yet.
                    </p>
                ) : (
                    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4 mt-8">
                        {allBreweries.map((brewery) => (
                            <BreweryCard key={brewery.breweryPostId} brewery={brewery} />
                        ))}
                        {fetcher.state !== 'idle' &&
                            Array.from({ length: PAGE_SIZE }).map((_, index) => (
                                <div key={index} className="skeleton h-32 w-full rounded-box" />
                            ))}
                    </div>
                )}

                {hasMore && <div ref={sentinelRef} className="h-1" />}
            </div>
        </div>
    );
};

export default Breweries;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
