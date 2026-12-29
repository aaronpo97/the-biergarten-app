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
    hint: string;
}

const ChoiceRow = ({
    legend,
    help,
    options,
    value,
    onSelect,
}: {
    legend: string;
    help: string;
    options: Option[];
    value: string;
    onSelect: (id: string) => void;
}) => (
    <fieldset className="m-0 border-0 p-0">
        <legend className="label p-0 text-sm font-semibold text-base-content">{legend}</legend>
        <p className="mt-0.5 mb-2 text-xs text-base-content/70">{help}</p>
        <div className="flex flex-wrap gap-1.5">
            {[{ id: 'any', label: 'Any', hint: '' }, ...options].map((option) => (
                <button
                    key={option.id}
                    type="button"
                    aria-pressed={value === option.id}
                    onClick={() => onSelect(option.id)}
                    className={`btn btn-sm ${value === option.id ? 'btn-primary' : 'btn-outline btn-primary'}`}
                >
                    {option.label}
                    {option.hint && (
                        <span className="hidden font-normal opacity-70 sm:inline">
                            {option.hint}
                        </span>
                    )}
                </button>
            ))}
        </div>
    </fieldset>
);

const StyleMatchmaker = ({ choice, onChange, matchCount }: StyleMatchmakerProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-4 p-4 sm:p-6">
            <div>
                <h3 className="card-title text-lg leading-tight">Find your style</h3>
                <p className="m-0 text-sm text-base-content/70">
                    Three picks, then read the matches below.{' '}
                    <a href="#taste-glossary" className="link link-primary">
                        What these words mean
                    </a>
                </p>
            </div>

            <ChoiceRow
                legend="Colour"
                help={`How dark the beer looks, measured on the 1 to ${MAX_SRM} SRM scale.`}
                options={COLOUR_BANDS.map((band) => ({
                    id: band.id,
                    label: band.label,
                    hint: '',
                }))}
                value={choice.colour}
                onSelect={(id) => onChange({ ...choice, colour: id as MatchmakerChoice['colour'] })}
            />

            <ChoiceRow
                legend="Malty or hoppy"
                help="Which side leads: malt brings bread and caramel, hops bring bitterness and citrus."
                options={BITTERNESS_BUCKETS.map((bucket) => ({
                    id: bucket.id,
                    label: bucket.label,
                    hint: bucket.hint,
                }))}
                value={choice.bitterness}
                onSelect={(id) =>
                    onChange({ ...choice, bitterness: id as MatchmakerChoice['bitterness'] })
                }
            />

            <ChoiceRow
                legend="Sessionable or strong"
                help="Whether you can have a few over an evening or want one glass and some time."
                options={STRENGTH_BUCKETS.map((bucket) => ({
                    id: bucket.id,
                    label: bucket.label,
                    hint: bucket.hint,
                }))}
                value={choice.strength}
                onSelect={(id) =>
                    onChange({ ...choice, strength: id as MatchmakerChoice['strength'] })
                }
            />

            <p className="m-0 text-sm font-semibold tabular-nums">
                {matchCount === 0
                    ? 'Nothing matches all three picks'
                    : `${matchCount} ${matchCount === 1 ? 'style matches' : 'styles match'}`}
            </p>
        </div>
    </div>
);

export default StyleMatchmaker;
