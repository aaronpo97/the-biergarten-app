import PanelCard from '../../../../../components/ui/PanelCard';
import { DETAIL_BADGE } from './detail-classes';

interface PairingsCardProps {
    pairings: string[];
    servingNote: string;
}

const PairingsCard = ({ pairings, servingNote }: PairingsCardProps) => (
    <PanelCard title="At the table">
        <div className="flex flex-col gap-1">
            <p className="m-0 text-sm font-bold">Pairs with</p>
            <ul className="m-0 flex list-none flex-wrap gap-2 p-0">
                {pairings.map((pairing) => (
                    <li key={pairing}>
                        <span className={DETAIL_BADGE}>{pairing}</span>
                    </li>
                ))}
            </ul>
        </div>
        <div className="flex flex-col gap-1">
            <p className="m-0 text-sm font-bold">Serving</p>
            <p className="m-0 text-base leading-normal text-base-content/70">{servingNote}</p>
        </div>
    </PanelCard>
);

export default PairingsCard;
