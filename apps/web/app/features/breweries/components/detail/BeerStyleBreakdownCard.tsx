import { useMemo } from 'react';
import SidebarCard from '../shared/SidebarCard';
import type { FillerBeer } from '../../utils/filler-brewery-detail';

interface BeerStyleBreakdownCardProps {
    beers: FillerBeer[];
    className?: string;
}

const BeerStyleBreakdownCard = ({ beers, className }: BeerStyleBreakdownCardProps) => {
    const styles = useMemo(() => {
        const counts = new Map<string, number>();
        beers.forEach((beer) => counts.set(beer.style, (counts.get(beer.style) ?? 0) + 1));
        return [...counts.entries()].sort((a, b) => b[1] - a[1]);
    }, [beers]);
    const maxCount = Math.max(...styles.map(([, count]) => count));

    return (
        <SidebarCard title="Beer styles" className={className}>
            {styles.map(([style, count]) => (
                <div
                    key={style}
                    // The paired layout sets the rows side by side, so they drop the dividers.
                    className="flex min-w-0 flex-col gap-1 border-b border-base-300 pb-3 last:border-b-0 last:pb-0 tablet:@paired:border-b-0 tablet:@paired:pb-0"
                >
                    <div className="flex flex-wrap items-center justify-between gap-2 text-sm">
                        <span className="text-base-content/70">{style}</span>
                        <span className="font-semibold tabular-nums">{count}</span>
                    </div>
                    <progress
                        className="progress progress-primary h-1.5 bg-base-300"
                        value={count}
                        max={maxCount}
                    />
                </div>
            ))}
        </SidebarCard>
    );
};

export default BeerStyleBreakdownCard;
