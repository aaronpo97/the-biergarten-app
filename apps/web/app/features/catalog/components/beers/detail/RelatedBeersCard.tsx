import type { RelatedBeer } from '../../../utils/filler-beers';
import PanelCard from '../../../../../components/ui/PanelCard';
import RelatedBeerMiniCard from './RelatedBeerMiniCard';

interface RelatedBeersCardProps {
    title: string;
    beers: RelatedBeer[];
}

const RelatedBeersCard = ({ title, beers }: RelatedBeersCardProps) => (
    <PanelCard title={title}>
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
            {beers.map((beer) => (
                <RelatedBeerMiniCard key={beer.id} beer={beer} />
            ))}
        </div>
    </PanelCard>
);

export default RelatedBeersCard;
