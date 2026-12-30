import type { TasteProfile } from '../types';
import PanelCard from '../../../../../components/ui/PanelCard';

const TASTE_LABELS: [key: keyof TasteProfile, label: string][] = [
    ['bitterness', 'Bitterness'],
    ['sweetness', 'Sweetness'],
    ['body', 'Body'],
    ['roast', 'Roast'],
    ['acidity', 'Acidity'],
];

const FlavourProfileCard = ({ taste }: { taste: TasteProfile }) => (
    <PanelCard title="Flavour profile">
        <div className="flex flex-col gap-3">
            {TASTE_LABELS.map(([key, label]) => (
                <div
                    key={key}
                    className="grid grid-cols-[5rem_minmax(0,1fr)_1.25rem] items-center gap-2"
                >
                    <span className="text-sm">{label}</span>
                    <progress
                        className="progress progress-primary h-1.5 w-full bg-base-300"
                        value={taste[key]}
                        max={10}
                        aria-label={`${label} ${taste[key]} out of 10`}
                    />
                    <span className="text-xs text-base-content/70 tabular-nums">{taste[key]}</span>
                </div>
            ))}
        </div>
    </PanelCard>
);

export default FlavourProfileCard;
