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
    <div className="grid grid-cols-[4rem_minmax(0,1fr)] items-center gap-3 border-base-300 py-2 not-first:border-t">
        <span className="text-sm text-base-content/70">{label}</span>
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
                <div className="flex flex-wrap items-start gap-4">
                    <div className="min-w-0 flex-[1_1_18rem]">
                        <ChipRow label="Aroma" items={aroma} />
                        <ChipRow label="Flavour" items={flavour} />
                        <ChipRow label="Finish" items={finish} />
                    </div>
                    {ingredients.length > 0 && (
                        <div className="min-w-0 flex-[1_1_15rem] rounded-lg bg-base-200 px-4 py-3 text-sm">
                            <p className="m-0 font-bold">Ingredients and brewing</p>
                            <dl className="m-0">
                                {ingredients.map((ingredient) => (
                                    <div
                                        className="flex justify-between gap-3 py-1"
                                        key={ingredient.label}
                                    >
                                        <dt className="text-base-content/70">{ingredient.label}</dt>
                                        <dd className="m-0 text-right font-semibold">
                                            {ingredient.value}
                                        </dd>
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
