import { Link } from 'react-router';
import type { FillerStyleBeer } from '../../../utils/filler-style-detail';
import PanelCard from '../../../../../components/ui/PanelCard';

interface StyleBeersCardProps {
    beers: FillerStyleBeer[];
    styleName: string;
}

const StyleBeersCard = ({ beers, styleName }: StyleBeersCardProps) => (
    <PanelCard title={`${styleName} on the site`} aside={`${beers.length} beers`}>
        <ul className="list bg-base-100">
            {beers.map((beer) => (
                <li key={beer.id} className="list-row px-0">
                    <div>
                        <p className="m-0 font-semibold">{beer.name}</p>
                        <Link
                            to={`/breweries/${beer.breweryId}`}
                            className="link link-hover text-sm text-base-content/70"
                        >
                            {beer.breweryName}
                        </Link>
                    </div>
                    <div className="flex shrink-0 gap-1.5 self-center">
                        <span className="badge border-base-300 bg-base-300 badge-sm tabular-nums">
                            {beer.abv.toFixed(1)}%
                        </span>
                        <span className="badge border-base-300 bg-base-300 badge-sm tabular-nums">
                            {beer.ibu} IBU
                        </span>
                    </div>
                </li>
            ))}
        </ul>
        <Link to="/beers" className="link link-primary self-start text-sm">
            Browse every beer
        </Link>
    </PanelCard>
);

export default StyleBeersCard;
