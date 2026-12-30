import type { FillerBeerStyle } from '../../../utils/filler-beer-styles';
import EmptyState from '../../../../../components/ui/EmptyState';
import BeerStyleCard from '../BeerStyleCard';

export const PAGE_SIZE = 24;

interface StyleGridProps {
    styles: FillerBeerStyle[];
    totals: Record<string, number>;
    visibleCount: number;
    onShowMore: () => void;
    onClearFilters: () => void;
}

const StyleGrid = ({
    styles,
    totals,
    visibleCount,
    onShowMore,
    onClearFilters,
}: StyleGridProps) => {
    if (styles.length === 0) {
        return (
            <EmptyState
                action={
                    <button type="button" className="btn btn-primary" onClick={onClearFilters}>
                        Start over
                    </button>
                }
            >
                Nothing fits all of those. Try removing a filter.
            </EmptyState>
        );
    }

    const visible = styles.slice(0, visibleCount);
    const remaining = styles.length - visible.length;

    return (
        <div className="flex flex-col gap-3">
            <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,15rem),1fr))] gap-2">
                {visible.map((style) => (
                    <BeerStyleCard key={style.slug} style={style} beerCount={totals[style.slug]} />
                ))}
            </div>
            {remaining > 0 && (
                <button
                    type="button"
                    className="btn btn-outline btn-primary self-center"
                    onClick={onShowMore}
                >
                    Show {Math.min(remaining, PAGE_SIZE)} more
                    <span className="font-normal opacity-70 tabular-nums">{remaining} left</span>
                </button>
            )}
        </div>
    );
};

export default StyleGrid;
