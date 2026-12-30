import { Link } from 'react-router';
import type { FillerStyleBrewery } from '../../../utils/filler-style-detail';
import PanelCard from '../../../../../components/ui/PanelCard';

interface StyleBreweriesCardProps {
    breweries: FillerStyleBrewery[];
    styleName: string;
}

const StyleBreweriesCard = ({ breweries, styleName }: StyleBreweriesCardProps) => {
    const maxCount = Math.max(...breweries.map((brewery) => brewery.beerCount), 1);

    return (
        <PanelCard title="Breweries known for it" aside={`Most ${styleName} first`}>
            <ol className="m-0 flex list-none flex-col gap-3 p-0">
                {breweries.map((brewery) => (
                    <li
                        key={brewery.id}
                        className="flex flex-col gap-1 border-base-300 not-last:border-b not-last:pb-3"
                    >
                        <div className="flex items-baseline justify-between gap-2 text-sm">
                            <Link
                                to={`/breweries/${brewery.id}`}
                                className="link link-hover min-w-0 wrap-anywhere text-base-content/70"
                            >
                                {brewery.name}
                            </Link>
                            <span className="shrink-0 font-semibold tabular-nums">
                                {brewery.beerCount}
                            </span>
                        </div>
                        <progress
                            className="progress h-1.5 bg-base-300 progress-primary"
                            value={brewery.beerCount}
                            max={maxCount}
                            aria-label={`${brewery.name}, ${brewery.beerCount} beers in this style`}
                        />
                        <span className="text-sm text-base-content/70">{brewery.regionLabel}</span>
                    </li>
                ))}
            </ol>
        </PanelCard>
    );
};

export default StyleBreweriesCard;
