import SidebarCard from '../shared/SidebarCard';
import KeyValueRow from '../shared/KeyValueRow';

interface BreweryDetailsCardProps {
    foundedYear: number | null;
    type: string | null;
    beerCount: number;
}

const BreweryDetailsCard = ({ foundedYear, type, beerCount }: BreweryDetailsCardProps) => (
    <SidebarCard title="Details" divided>
        {foundedYear !== null && <KeyValueRow label="Founded" value={foundedYear} />}
        {type !== null && <KeyValueRow label="Type" value={type} />}
        <KeyValueRow label="Beers listed" value={beerCount} />
    </SidebarCard>
);

export default BreweryDetailsCard;
