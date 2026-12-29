import { MapPin } from 'iconoir-react';
import type { BeerVenue } from '../types';
import EmptyState from '../../../../../components/ui/EmptyState';
import PanelCard from '../../../../../components/ui/PanelCard';

interface WhereToFindItCardProps {
    venues: BeerVenue[];
}

const WhereToFindItCard = ({ venues }: WhereToFindItCardProps) => (
    <PanelCard title="Where to find it" aside="Mock data">
        {venues.length === 0 ? (
            <EmptyState>No venues have reported stocking this beer.</EmptyState>
        ) : (
            <>
                <div className="flex flex-col gap-2.5">
                    {venues.map((venue) => (
                        <div
                            key={venue.name}
                            className="border border-base-content/10 rounded-field p-3 flex flex-col gap-1"
                        >
                            <div className="flex justify-between items-baseline gap-3">
                                <span className="font-bold">{venue.name}</span>
                                <span className="text-sm text-base-content/70 tabular-nums flex items-center gap-1">
                                    <MapPin className="size-3.5" aria-hidden="true" />
                                    {venue.distance}
                                </span>
                            </div>
                            <div className="flex flex-wrap gap-1.5">
                                {venue.formats.map((format) => (
                                    <span
                                        key={format}
                                        className="badge border-base-300 bg-base-300 badge-sm"
                                    >
                                        {format}
                                    </span>
                                ))}
                            </div>
                        </div>
                    ))}
                </div>
                <p className="text-xs text-base-content/70 mt-3 mb-0">
                    Distances use a sample location. Venue data is not in the database yet.
                </p>
            </>
        )}
    </PanelCard>
);

export default WhereToFindItCard;
