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
                <div className="flex flex-col gap-3">
                    {venues.map((venue) => (
                        <div
                            key={venue.name}
                            className="flex flex-col gap-1 border-b border-base-300 pb-3"
                        >
                            <div className="flex flex-wrap items-center justify-between gap-2 text-sm">
                                <span className="text-base-content/70">{venue.name}</span>
                                <span className="font-semibold tabular-nums">{venue.distance}</span>
                            </div>
                            <div className="flex flex-wrap gap-2">
                                {venue.formats.map((format) => (
                                    <span
                                        key={format}
                                        className="badge border-base-300 bg-base-300"
                                    >
                                        {format}
                                    </span>
                                ))}
                            </div>
                        </div>
                    ))}
                </div>
                <p className="m-0 text-base-content/70">
                    Distances use a sample location. Venue data is not in the database yet.
                </p>
            </>
        )}
    </PanelCard>
);

export default WhereToFindItCard;
