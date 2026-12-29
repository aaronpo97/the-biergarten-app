import type { BeerIngredient } from '../types';
import EmptyState from '../../../../../components/ui/EmptyState';
import PanelCard from '../../../../../components/ui/PanelCard';

interface TastingNotesCardProps {
    aroma: string[];
    flavour: string[];
    finish: string[];
    ingredients: BeerIngredient[];
}

const ChipRow = ({ label, items }: { label: string; items: string[] }) => (
    <div>
        <div className="text-sm text-base-content/70 mb-1.5">{label}</div>
        <div className="flex flex-wrap gap-2">
            {items.map((item) => (
                <span key={item} className="badge border-base-300 bg-base-300">
                    {item}
                </span>
            ))}
        </div>
    </div>
);

const TastingNotesCard = ({ aroma, flavour, finish, ingredients }: TastingNotesCardProps) => {
    const hasNotes = aroma.length > 0 || flavour.length > 0 || finish.length > 0;

    return (
        <PanelCard title="Tasting notes" aside="Mock data">
            {hasNotes ? (
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-6">
                    <div className="flex flex-col gap-4">
                        <ChipRow label="Aroma" items={aroma} />
                        <ChipRow label="Flavour" items={flavour} />
                        <ChipRow label="Finish" items={finish} />
                    </div>
                    {ingredients.length > 0 && (
                        <div>
                            <div className="text-sm text-base-content/70 mb-1.5">
                                Ingredients and brewing
                            </div>
                            <dl className="grid grid-cols-[auto_1fr] gap-x-4 gap-y-1.5 text-sm m-0">
                                {ingredients.map((ingredient) => (
                                    <div className="contents" key={ingredient.label}>
                                        <dt className="text-base-content/70">{ingredient.label}</dt>
                                        <dd className="m-0">{ingredient.value}</dd>
                                    </div>
                                ))}
                            </dl>
                        </div>
                    )}
                </div>
            ) : (
                <EmptyState>No tasting notes yet.</EmptyState>
            )}
        </PanelCard>
    );
};

export default TastingNotesCard;
