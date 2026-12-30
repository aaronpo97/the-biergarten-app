import StarRating from '../../../../../components/ui/StarRating';
import EmptyState from '../../../../../components/ui/EmptyState';
import PanelCard from '../../../../../components/ui/PanelCard';

interface RatingsCardProps {
    avgRating: number;
    ratingCount: number;
    histogram?: [number, number, number, number, number];
}

const RatingsCard = ({ avgRating, ratingCount, histogram }: RatingsCardProps) => {
    const histogramMax = histogram ? Math.max(...histogram, 1) : 0;

    return (
        <PanelCard title="Ratings" aside="Mock data">
            {ratingCount === 0 ? (
                <EmptyState>No ratings yet. Check in to give the first score.</EmptyState>
            ) : (
                <div className="flex flex-wrap items-start gap-4">
                    <div className="flex flex-col items-center gap-1">
                        <span className="font-serif font-bold text-[2.5rem] leading-normal tabular-nums">
                            {avgRating.toFixed(1)}
                        </span>
                        <StarRating value={avgRating} size="md" />
                        <span className="text-xs text-base-content/70 tabular-nums">
                            {ratingCount} ratings
                        </span>
                    </div>
                    {histogram && (
                        <div className="flex min-w-36 flex-1 flex-col gap-1">
                            {histogram.map((count, i) => (
                                <div
                                    key={i}
                                    className="grid grid-cols-[1.5rem_minmax(0,1fr)_2rem] items-center gap-2 text-xs text-base-content/70"
                                >
                                    <span className="tabular-nums">{5 - i}★</span>
                                    <progress
                                        className="progress progress-primary h-1.5 w-full bg-base-300"
                                        value={count}
                                        max={histogramMax}
                                        aria-label={`${count} ratings of ${5 - i} stars`}
                                    />
                                    <span className="tabular-nums text-right">{count}</span>
                                </div>
                            ))}
                        </div>
                    )}
                </div>
            )}
        </PanelCard>
    );
};

export default RatingsCard;
