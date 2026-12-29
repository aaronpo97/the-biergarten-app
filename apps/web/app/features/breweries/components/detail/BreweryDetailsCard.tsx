import SidebarCard from '../shared/SidebarCard';
import KeyValueRow from '../shared/KeyValueRow';

interface BreweryDetailsCardProps {
    foundedYear: number;
    type: string;
    beerCount: number;
}

const BreweryDetailsCard = ({ foundedYear, type, beerCount }: BreweryDetailsCardProps) => (
    <SidebarCard title="Details" divided>
        <KeyValueRow label="Founded" value={foundedYear} />
        <KeyValueRow label="Type" value={type} />
        <KeyValueRow label="Beers listed" value={beerCount} />
    </SidebarCard>
);

export default BreweryDetailsCard;
