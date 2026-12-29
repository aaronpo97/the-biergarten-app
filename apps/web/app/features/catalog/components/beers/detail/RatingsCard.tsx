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
                <div className="flex items-center gap-5">
                    <div className="flex flex-col items-center gap-1">
                        <span className="font-serif font-bold text-5xl tabular-nums">
                            {avgRating.toFixed(1)}
                        </span>
                        <StarRating value={avgRating} size="md" />
                        <span className="text-sm text-base-content/70 tabular-nums">
                            {ratingCount} ratings
                        </span>
                    </div>
                    {histogram && (
                        <div className="flex-1 flex flex-col gap-1.5">
                            {histogram.map((count, i) => (
                                <div
                                    key={i}
                                    className="grid grid-cols-[22px_1fr_34px] gap-2 items-center text-sm"
                                >
                                    <span className="tabular-nums">{5 - i}★</span>
                                    <progress
                                        className="progress progress-primary"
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
