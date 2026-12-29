import type { FillerBeerStyle } from '../../../utils/filler-beer-styles';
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
            <div className="card bg-base-100 shadow">
                <div className="card-body items-start gap-3 p-4 sm:p-8">
                    <h3 className="card-title text-lg leading-tight">
                        No styles match all of those
                    </h3>
                    <p className="m-0 max-w-prose text-base-content/70">
                        Dark and hoppy is a narrow corner of the catalogue. Widen one pick, or
                        search a word from a style&apos;s description instead, like smoked, oak or
                        coriander.
                    </p>
                    <button type="button" className="btn btn-primary" onClick={onClearFilters}>
                        Start over
                    </button>
                </div>
            </div>
        );
    }

    const visible = styles.slice(0, visibleCount);
    const remaining = styles.length - visible.length;

    return (
        <div className="flex flex-col gap-4">
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-3">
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
