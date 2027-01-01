import { lazy, Suspense } from 'react';
import SidebarCard from '../shared/SidebarCard';
import ClientOnlyMap from '../shared/ClientOnlyMap';
import { formatBreweryAddress } from '../../utils/format-address';
import type { BreweryLocation } from '../../breweries.server';

const BreweryLocationMap = lazy(() => import('./BreweryLocationMap'));

interface LocationCardProps {
    breweryName: string;
    location: BreweryLocation | null;
    website: string | null;
}

const MAP_PLACEHOLDER_CLASS = 'skeleton aspect-2/1 max-h-40 w-full rounded-field';

// The value goes into an href, so only web protocols can become a link.
const isWebUrl = (value: string) =>
    URL.canParse(value) && ['http:', 'https:'].includes(new URL(value).protocol);

const LocationCard = ({ breweryName, location, website }: LocationCardProps) => (
    <SidebarCard title="Location">
        {location?.coordinates && (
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
        {location && (
            <p className="text-sm leading-relaxed m-0">{formatBreweryAddress(location)}</p>
        )}
        {website !== null && isWebUrl(website) && (
            <a
                href={website}
                className="btn btn-sm max-w-full self-start border-base-300 bg-base-300"
                target="_blank"
                rel="noreferrer"
            >
                <span className="truncate">
                    {website.replace(/^https?:\/\//i, '').replace(/\/$/, '')}
                </span>
            </a>
        )}
    </SidebarCard>
);

export default LocationCard;
