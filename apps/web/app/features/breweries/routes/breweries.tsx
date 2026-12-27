import { useState } from 'react';
import { Link } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import FeaturedBreweryCard from '../components/overview/FeaturedBreweryCard';
import NearbyBreweriesSection from '../components/overview/nearby/NearbyBreweriesSection';
import RecentBreweries from '../components/overview/RecentBreweries';
import { getBreweries, getBreweryCount, getFeaturedBrewery } from '../breweries.server';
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
    const [featured, newest, totalCount] = await Promise.all([
        getFeaturedBrewery(),
        getBreweries(4, 0),
        getBreweryCount(),
    ]);
    // One extra brewery is requested so that three remain when the featured one is among them.
    const recent = newest
        .filter((brewery) => brewery.breweryPostId !== featured?.breweryPostId)
        .slice(0, 3);
    return { featured, recent, totalCount };
};

const Breweries = ({ loaderData }: Route.ComponentProps) => {
    const { featured, recent, totalCount } = loaderData;
    const [selectedId, setSelectedId] = useState<string | null>(null);

    const featuredPin = featured?.location?.coordinates
        ? {
              id: featured.breweryPostId,
              name: featured.breweryName,
              latitude: featured.location.coordinates.latitude,
              longitude: featured.location.coordinates.longitude,
          }
        : null;

    const fallbackCenter = featured?.location?.coordinates
        ? {
              latitude: featured.location.coordinates.latitude,
              longitude: featured.location.coordinates.longitude,
              label: featured.location.cityName,
          }
        : null;

    // The API serves the newest brewery when today has no feature, so the date can be older.
    const latestFeature = featured?.featuredDates[0];
    const featuredToday =
        latestFeature === new Date().toISOString().slice(0, 10) ? latestFeature : null;

    return (
        <div className="min-h-dvh bg-base-200 text-base-content pb-16">
            <div className="max-w-7xl mx-auto px-5 pt-6 sm:pt-10">
                <h1 className="font-serif text-4xl sm:text-5xl font-bold leading-tight mb-2">
                    Breweries
                </h1>
                <p className="text-lg text-base-content/70 max-w-xl m-0">
                    Discover our partner breweries — start with today&apos;s feature, then see
                    what&apos;s pouring near you.
                </p>
            </div>

            {featured && (
                <section className="max-w-7xl mx-auto px-5 pt-8">
                    <div className="flex items-baseline gap-3 mb-3.5">
                        <h2 className="font-serif text-2xl m-0">Today's featured brewery</h2>
                        {featuredToday && (
                            <span className="badge badge-primary badge-sm font-bold">
                                {new Date(featuredToday).toLocaleDateString('en-CA', {
                                    dateStyle: 'long',
                                    timeZone: 'UTC',
                                })}
                            </span>
                        )}
                    </div>
                    <FeaturedBreweryCard
                        brewery={featured}
                        onShowOnMap={() => {
                            setSelectedId(featured.breweryPostId);
                            document
                                .getElementById('breweries-near-you')
                                ?.scrollIntoView({ behavior: 'smooth' });
                        }}
                    />
                </section>
            )}

            <NearbyBreweriesSection
                featured={featuredPin}
                fallbackCenter={fallbackCenter}
                selectedId={selectedId}
                onSelect={setSelectedId}
            />

            <RecentBreweries breweries={recent} />

            <section className="max-w-7xl mx-auto px-5 pt-11">
                <div className="bg-[var(--color-highlight)] text-[var(--color-highlight-content)] rounded-box p-5 sm:p-7 flex items-center justify-between gap-6 flex-wrap">
                    <div>
                        <h2 className="font-serif text-2xl mb-1">
                            Looking for something specific?
                        </h2>
                        <p className="m-0">
                            All {totalCount} partner breweries, filterable by country, region, and
                            beer style.
                        </p>
                    </div>
                    <Link to="/breweries/directory" className="btn btn-primary w-full sm:w-auto">
                        Browse the full directory
                    </Link>
                </div>
            </section>
        </div>
    );
};

export default Breweries;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
