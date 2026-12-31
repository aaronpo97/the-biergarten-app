import { useState } from 'react';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import FeaturedBreweryCard from '../components/overview/FeaturedBreweryCard';
import FeaturedNearbyBreweries from '../components/overview/nearby/FeaturedNearbyBreweries';
import RecentBreweries from '../components/overview/RecentBreweries';
import {
    getBreweries,
    getBreweryCount,
    getBreweryLocations,
    getFeaturedBrewery,
} from '../breweries.server';
import type { Route } from './+types/breweries';

export const meta = ({}: Route.MetaArgs) => {
    return [
        { title: 'Breweries | The Biergarten App' },
        {
            name: 'description',
            content: 'Discover featured and recently added breweries on The Biergarten App.',
        },
    ];
};

export const loader = async () => {
    const featuredRequest = getFeaturedBrewery();
    const [featured, newest, totalCount, locatedBrewery] = await Promise.all([
        featuredRequest,
        getBreweries(4, 0),
        getBreweryCount(),
        // The map needs a fallback centre if the featured brewery has no coordinates.
        featuredRequest.then(async (brewery) =>
            brewery && !brewery.location?.coordinates
                ? ((await getBreweryLocations()).find((other) => other.location?.coordinates) ??
                  null)
                : null,
        ),
    ]);
    // One extra brewery is requested so that three remain when the featured one is among them.
    const recent = newest
        .filter((brewery) => brewery.breweryPostId !== featured?.breweryPostId)
        .slice(0, 3);
    return { featured, recent, totalCount, locatedBrewery };
};

const Breweries = ({ loaderData }: Route.ComponentProps) => {
    const { featured, recent, totalCount, locatedBrewery } = loaderData;
    const [selectedId, setSelectedId] = useState<string | null>(null);

    // The API serves the newest brewery when today has no feature, so the date can be older.
    const latestFeature = featured?.featuredDates[0];
    const featuredToday =
        latestFeature === new Date().toISOString().slice(0, 10) ? latestFeature : null;

    return (
        <div className="bg-base-200 px-[clamp(16px,2.6vw,20px)] pt-[clamp(20px,4vw,32px)] pb-[clamp(40px,8vw,64px)] text-base-content tablet:max-lg:px-8 flex-1">
            <div className="mx-auto flex max-w-308 flex-col gap-4">
                <div className="flex flex-col gap-2">
                    <h1 className="mb-1 font-serif text-hero">Breweries</h1>
                    <p className="m-0 max-w-[520px] text-base-content/70">
                        Discover our partner breweries — see what&apos;s pouring near you, then meet
                        today&apos;s featured brewery.
                    </p>
                </div>

                <FeaturedNearbyBreweries
                    featured={featured}
                    locatedBrewery={locatedBrewery}
                    selectedId={selectedId}
                    onSelect={setSelectedId}
                />

                <div className="flex flex-wrap items-stretch gap-4">
                    {featured && (
                        <div className="min-w-0 flex-[3_1_24rem]">
                            <FeaturedBreweryCard
                                brewery={featured}
                                featuredToday={featuredToday}
                                onShowOnMap={() => {
                                    setSelectedId(featured.breweryPostId);
                                    document
                                        .getElementById('breweries-near-you')
                                        ?.scrollIntoView({ behavior: 'smooth' });
                                }}
                            />
                        </div>
                    )}
                    {totalCount > 0 && (
                        <div className="min-w-0 flex-[2_1_17rem]">
                            <RecentBreweries breweries={recent} totalCount={totalCount} />
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
};

export default Breweries;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
