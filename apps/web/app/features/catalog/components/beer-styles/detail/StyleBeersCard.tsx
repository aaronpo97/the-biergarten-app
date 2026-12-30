import { Link } from 'react-router';
import type { FillerStyleBeer } from '../../../utils/filler-style-detail';
import PanelCard from '../../../../../components/ui/PanelCard';
import { DETAIL_BADGE, QUIET_BUTTON } from './detail-classes';

interface StyleBeersCardProps {
    beers: FillerStyleBeer[];
    styleName: string;
}

const StyleBeersCard = ({ beers, styleName }: StyleBeersCardProps) => (
    <PanelCard title={`${styleName} on the site`} aside={`${beers.length} beers`}>
        <ul className="m-0 flex list-none flex-col gap-3 p-0 text-sm">
            {beers.map((beer) => (
                <li
                    key={beer.id}
                    className="flex items-center justify-between gap-3 border-t border-base-300 pt-3"
                >
                    <div className="flex min-w-0 flex-1 flex-col items-start">
                        <p className="m-0 max-w-full font-bold wrap-anywhere">{beer.name}</p>
                        <Link
                            to={`/breweries/${beer.breweryId}`}
                            className="link link-hover max-w-full text-base-content/70 wrap-anywhere"
                        >
                            {beer.breweryName}
                        </Link>
                    </div>
                    <div className="flex shrink-0 flex-wrap justify-end gap-2">
                        <span className={`${DETAIL_BADGE} tabular-nums`}>
                            {beer.abv.toFixed(1)}%
                        </span>
                        <span className={`${DETAIL_BADGE} tabular-nums`}>{beer.ibu} IBU</span>
                    </div>
                </li>
            ))}
        </ul>
        <Link to="/beers" className={QUIET_BUTTON}>
            Browse every beer
        </Link>
    </PanelCard>
);

export default StyleBeersCard;
