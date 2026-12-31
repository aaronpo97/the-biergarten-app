import { COLOUR_BANDS, MAX_SRM, type ColourBandId } from '../../../utils/srm-colour';
import {
    BITTERNESS_BUCKETS,
    STRENGTH_BUCKETS,
    type BitternessBucketId,
    type StrengthBucketId,
} from '../../../utils/style-taste';

export interface MatchmakerChoice {
    colour: ColourBandId | 'any';
    bitterness: BitternessBucketId | 'any';
    strength: StrengthBucketId | 'any';
}

interface StyleMatchmakerProps {
    choice: MatchmakerChoice;
    onChange: (choice: MatchmakerChoice) => void;
    matchCount: number;
}

interface Option {
    id: string;
    label: string;
    hint?: string;
}

const ChoiceRow = ({
    legend,
    help,
    helpClassName = 'text-sm',
    className = '',
    options,
    value,
    onSelect,
}: {
    legend: string;
    help: string;
    helpClassName?: string;
    className?: string;
    options: readonly Option[];
    value: string;
    onSelect: (id: string) => void;
}) => (
    <fieldset className={`m-0 min-w-0 border-0 p-0 ${className}`}>
        <legend className="p-0 text-sm font-bold">{legend}</legend>
        <p className={`my-2 text-base-content/70 ${helpClassName}`}>{help}</p>
        <div className="flex flex-wrap overflow-hidden rounded-lg border border-primary">
            {[{ id: 'any', label: 'Any' }, ...options].map((option) => (
                <button
                    key={option.id}
                    type="button"
                    aria-pressed={value === option.id}
                    title={option.hint}
                    onClick={() => onSelect(option.id)}
                    className={`btn btn-sm control-compact flex-auto rounded-none border-0 px-2.5 text-[0.8125rem]! shadow-[0_0_0_0.5px_var(--color-primary)] focus-visible:-outline-offset-4 ${
                        value === option.id
                            ? 'btn-primary focus-visible:outline-primary-content'
                            : 'btn-ghost text-primary'
                    }`}
                >
                    {option.label}
                </button>
            ))}
        </div>
    </fieldset>
);

const StyleMatchmaker = ({ choice, onChange, matchCount }: StyleMatchmakerProps) => (
    <div className="card @container bg-base-100 shadow">
        <div className="card-body gap-3 p-4 @xl:grid @xl:grid-cols-2 @xl:gap-x-6">
            <h3 className="col-span-full m-0 text-lg leading-tight">
                What are you in the mood for?
            </h3>
            <p className="col-span-full m-0 -mt-2 grow-0 text-base-content/70">
                Make up to three choices. The list updates as you go.
            </p>
            <a
                href="#taste-glossary"
                className="btn btn-sm col-span-full min-h-9 self-start justify-self-start border-base-300 bg-base-300"
            >
                What these words mean
            </a>

            <ChoiceRow
                legend="Colour"
                help={`How dark the beer looks, 1 to ${MAX_SRM} SRM.`}
                helpClassName="text-base"
                className="col-span-full"
                options={COLOUR_BANDS}
                value={choice.colour}
                onSelect={(id) => onChange({ ...choice, colour: id as MatchmakerChoice['colour'] })}
            />

            <ChoiceRow
                legend="Malty or hoppy"
                help="Bready and sweet, or bitter and aromatic."
                options={BITTERNESS_BUCKETS}
                value={choice.bitterness}
                onSelect={(id) =>
                    onChange({ ...choice, bitterness: id as MatchmakerChoice['bitterness'] })
                }
            />

            <ChoiceRow
                legend="Sessionable or strong"
                help="A few over an evening, or one to sip."
                options={STRENGTH_BUCKETS}
                value={choice.strength}
                onSelect={(id) =>
                    onChange({ ...choice, strength: id as MatchmakerChoice['strength'] })
                }
            />

            <p className="col-span-full m-0 grow-0 text-xs text-base-content/70 tabular-nums">
                {matchCount === 0
                    ? 'Nothing matches all three picks'
                    : `${matchCount} ${matchCount === 1 ? 'style matches' : 'styles match'}`}
            </p>
        </div>
    </div>
);

export default StyleMatchmaker;
