import { srmHex, MAX_SRM } from '../../../utils/srm-colour';
import type { BeerStyleProfile, TasteProfile } from '../types';
import PanelCard from '../../../../../components/ui/PanelCard';

// Static - the SRM scale never changes, so build its 40 swatches once.
const SRM_SWATCHES = Array.from({ length: MAX_SRM }, (_, i) => (
    <span key={i} className="flex-1" style={{ backgroundColor: srmHex(i + 1) }} />
));

interface RangeBarProps {
    label: string;
    value: number;
    unit: string;
    /** The typical range for the style; null when the style has no recorded range. */
    range: [number, number] | null;
    max: number;
}

const RangeBar = ({ label, value, unit, range, max }: RangeBarProps) => {
    if (range === null) {
        const pin = (Math.min(value, max) / max) * 100;
        return (
            <div>
                <div className="flex items-baseline justify-between gap-3">
                    <span className="text-xs font-bold uppercase tracking-wide text-base-content/70">
                        {label}
                    </span>
                    <span className="font-serif font-bold text-2xl tabular-nums">
                        {value}
                        <small className="font-sans font-normal text-sm text-base-content/70 ml-1">
                            {unit}
                        </small>
                    </span>
                </div>
                <div
                    className="relative h-3 mt-3 rounded-full bg-base-200 border border-base-content/10"
                    role="img"
                    aria-label={`${value}${unit} on a 0 to ${max}${unit} scale`}
                >
                    <div
                        className="absolute -top-1.5 w-1.5 h-6 rounded bg-base-content -translate-x-1/2"
                        style={{ left: `${pin}%` }}
                    />
                </div>
                <p className="text-xs text-base-content/70 mt-2 m-0">
                    No typical range is recorded for this style yet.
                </p>
            </div>
        );
    }

    const [lo, hi] = range;
    const left = (lo / max) * 100;
    const width = ((hi - lo) / max) * 100;
    const pin = (value / max) * 100;
    const inRange = value >= lo && value <= hi;

    return (
        <div>
            <div className="flex items-baseline justify-between gap-3">
                <span className="text-xs font-bold uppercase tracking-wide text-base-content/70">
                    {label}
                </span>
                <span className="font-serif font-bold text-2xl tabular-nums">
                    {value}
                    <small className="font-sans font-normal text-sm text-base-content/70 ml-1">
                        {unit}
                    </small>
                </span>
            </div>
            <div
                className="relative h-3 mt-3 rounded-full bg-base-200 border border-base-content/10"
                role="img"
                aria-label={`${value}${unit} against a style range of ${lo} to ${hi}${unit}`}
            >
                <div
                    className="absolute -inset-y-px rounded-full bg-primary/30 border border-primary"
                    style={{ left: `${left}%`, width: `${width}%` }}
                />
                <div
                    className="absolute -top-1.5 w-1.5 h-6 rounded bg-base-content -translate-x-1/2"
                    style={{ left: `${pin}%` }}
                />
            </div>
            <p className="text-xs text-base-content/70 mt-2 tabular-nums m-0">
                Typical for the style: {lo}–{hi}
                {unit}. {inRange ? 'Within range.' : value > hi ? 'Above range.' : 'Below range.'}
            </p>
        </div>
    );
};

const ColourScale = ({ srm, range }: { srm: number; range: [number, number] }) => {
    const [lo, hi] = range;
    const left = ((lo - 1) / (MAX_SRM - 1)) * 100;
    const width = ((hi - lo) / (MAX_SRM - 1)) * 100;
    const pin = ((srm - 1) / (MAX_SRM - 1)) * 100;

    return (
        <div>
            <div className="flex items-baseline justify-between gap-3">
                <span className="text-xs font-bold uppercase tracking-wide text-base-content/70">
                    Colour
                </span>
                <span className="font-serif font-bold text-2xl tabular-nums">{srm} SRM</span>
            </div>
            <div
                className="relative h-11 mt-3 rounded-field overflow-hidden border border-base-content/10 flex"
                role="img"
                aria-label={`${srm} SRM on a 1 to 40 scale; the style covers ${lo} to ${hi}`}
            >
                {SRM_SWATCHES}
                <div
                    className="absolute inset-y-0 rounded ring-2 ring-base-content ring-inset shadow-[0_0_0_2px_white]"
                    style={{ left: `${left}%`, width: `${width}%` }}
                />
                <div
                    className="absolute inset-y-0 w-1 bg-base-content shadow-[0_0_0_2px_white] -translate-x-1/2"
                    style={{ left: `${pin}%` }}
                />
            </div>
            <p className="text-xs text-base-content/70 mt-2 m-0">
                Bracket shows the style range ({lo}–{hi} SRM). Marker shows this beer.
            </p>
        </div>
    );
};

const TASTE_LABELS: [key: keyof TasteProfile, label: string][] = [
    ['bitterness', 'Bitterness'],
    ['sweetness', 'Sweetness'],
    ['body', 'Body'],
    ['roast', 'Roast'],
    ['acidity', 'Acidity'],
];

interface VitalStatisticsCardProps {
    abv: number;
    ibu: number;
    /** Null when the beer has no recorded colour; the colour scale is then left out. */
    srm: number | null;
    /** The style's typical ranges; absent when the style has none recorded. */
    profile?: BeerStyleProfile;
    taste?: TasteProfile;
}

const VitalStatisticsCard = ({ abv, ibu, srm, profile, taste }: VitalStatisticsCardProps) => (
    <PanelCard title="Vital statistics">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-7">
            <RangeBar
                label="Alcohol by volume"
                value={abv}
                unit="%"
                range={profile?.abvRange ?? null}
                max={12}
            />
            <RangeBar
                label="Bitterness"
                value={ibu}
                unit=" IBU"
                range={profile?.ibuRange ?? null}
                max={120}
            />
        </div>
        {srm !== null && profile && <ColourScale srm={srm} range={profile.srmRange} />}
        {taste && (
            <div>
                <span className="text-xs font-bold uppercase tracking-wide text-base-content/70">
                    Flavour profile
                </span>
                <div className="flex flex-col gap-2 mt-3">
                    {TASTE_LABELS.map(([key, label]) => (
                        <div
                            key={key}
                            className="grid grid-cols-[80px_1fr_28px] gap-3 items-center"
                        >
                            <span className="text-sm">{label}</span>
                            <progress
                                className="progress progress-primary"
                                value={taste[key]}
                                max={10}
                                aria-label={`${label} ${taste[key]} out of 10`}
                            />
                            <span className="text-sm tabular-nums text-right">{taste[key]}</span>
                        </div>
                    ))}
                </div>
            </div>
        )}
    </PanelCard>
);

export default VitalStatisticsCard;
