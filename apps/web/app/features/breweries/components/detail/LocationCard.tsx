import { lazy, Suspense } from 'react';
import SidebarCard from '../shared/SidebarCard';
import ClientOnlyMap from '../shared/ClientOnlyMap';
import { formatBreweryAddress } from '../../utils/format-address';
import type { BreweryLocation } from '../../breweries.server';

const BreweryLocationMap = lazy(() => import('./BreweryLocationMap'));

interface LocationCardProps {
    breweryName: string;
    location: BreweryLocation;
    website: string;
}

const MAP_PLACEHOLDER_CLASS = 'skeleton aspect-2/1 max-h-40 w-full rounded-field';

const LocationCard = ({ breweryName, location, website }: LocationCardProps) => (
    <SidebarCard title="Location">
        {location.coordinates && (
            <ClientOnlyMap
                placeholderClassName={MAP_PLACEHOLDER_CLASS}
                render={() => (
                    <Suspense fallback={<div className={MAP_PLACEHOLDER_CLASS} />}>
                        <BreweryLocationMap
                            latitude={location.coordinates!.latitude}
                            longitude={location.coordinates!.longitude}
                            label={`${breweryName} — ${location.addressLine1}`}
                        />
                    </Suspense>
                )}
            />
        )}
        <p className="text-sm leading-relaxed m-0">{formatBreweryAddress(location)}</p>
        <a
            href={`https://${website}`}
            className="btn btn-sm max-w-full self-start border-base-300 bg-base-300"
            target="_blank"
            rel="noreferrer"
        >
            <span className="truncate">{website}</span>
        </a>
    </SidebarCard>
);

export default LocationCard;
