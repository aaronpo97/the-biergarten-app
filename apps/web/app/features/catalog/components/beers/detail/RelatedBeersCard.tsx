import type { RelatedBeer } from '../types';
import PanelCard from '../../../../../components/ui/PanelCard';
import RelatedBeerMiniCard from './RelatedBeerMiniCard';

interface RelatedBeersCardProps {
    title: string;
    beers: RelatedBeer[];
}

const RelatedBeersCard = ({ title, beers }: RelatedBeersCardProps) => (
    <PanelCard title={title}>
        <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,17rem),1fr))] gap-3">
            {beers.map((beer) => (
                <RelatedBeerMiniCard key={beer.id} beer={beer} />
            ))}
        </div>
    </PanelCard>
);

export default RelatedBeersCard;
