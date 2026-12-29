import PanelCard from '../../../../../components/ui/PanelCard';

interface PairingsCardProps {
    pairings: string[];
    servingNote: string;
}

const PairingsCard = ({ pairings, servingNote }: PairingsCardProps) => (
    <PanelCard title="At the table">
        <div className="flex flex-col gap-1.5">
            <p className="m-0 text-sm font-semibold">Pairs with</p>
            <ul className="m-0 flex list-none flex-wrap gap-1.5 p-0">
                {pairings.map((pairing) => (
                    <li key={pairing}>
                        <span className="badge border-base-300 bg-base-300 badge-sm">
                            {pairing}
                        </span>
                    </li>
                ))}
            </ul>
        </div>
        <div className="flex flex-col gap-1">
            <p className="m-0 text-sm font-semibold">Serving</p>
            <p className="m-0 text-sm leading-6 text-base-content/70">{servingNote}</p>
        </div>
    </PanelCard>
);

export default PairingsCard;
