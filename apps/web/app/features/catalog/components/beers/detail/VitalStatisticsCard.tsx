import { srmHex, MAX_SRM } from '../../../utils/srm-colour';
import type { BeerStyleProfile } from '../types';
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

const StatHeading = ({ label, value }: { label: string; value: string }) => (
    <div className="flex flex-wrap items-center justify-between gap-1">
        <span className="text-sm text-base-content/70">{label}</span>
        <span className="font-serif text-subsection tabular-nums">{value}</span>
    </div>
);

const RangeBar = ({ label, value, unit, range, max }: RangeBarProps) => {
    const position = (n: number) => (Math.min(n, max) / max) * 100;

    return (
        <div className="flex min-w-0 flex-col gap-1">
            <StatHeading label={label} value={`${value} ${unit.trim()}`} />
            <div
                className="relative h-2.5 rounded-full bg-base-300"
                role="img"
                aria-label={
                    range
                        ? `${value}${unit} against a style range of ${range[0]} to ${range[1]}${unit}`
                        : `${value}${unit} on a 0 to ${max}${unit} scale`
                }
            >
                {range && (
                    <div
                        className="absolute inset-y-0 rounded-full bg-[var(--color-highlight)]"
                        style={{
                            left: `${position(range[0])}%`,
                            width: `${position(range[1]) - position(range[0])}%`,
                        }}
                    />
                )}
                <div
                    className="absolute -top-1 h-4.5 w-1 -translate-x-1/2 bg-base-content"
                    style={{ left: `${position(value)}%` }}
                />
            </div>
            <p className="m-0 text-base-content/70 tabular-nums">
                {range
                    ? `Typical for the style: ${range[0]}–${range[1]}${unit}. ${
                          value < range[0]
                              ? 'Below range.'
                              : value > range[1]
                                ? 'Above range.'
                                : 'Within range.'
                      }`
                    : 'No typical range is recorded for this style yet.'}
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
        <div className="flex flex-col gap-3">
            <StatHeading label="Colour" value={`${srm} SRM`} />
            <div
                className="relative flex h-8 overflow-hidden rounded-[0.625rem]"
                role="img"
                aria-label={`${srm} SRM on a 1 to 40 scale; the style covers ${lo} to ${hi}`}
            >
                {SRM_SWATCHES}
                <div
                    className="absolute inset-y-0 rounded-md border-2 border-white outline-1 -outline-offset-1 outline-base-content"
                    style={{ left: `${left}%`, width: `${width}%` }}
                />
                <div
                    className="absolute inset-y-0 w-1 -translate-x-1/2 bg-base-content shadow-[0_0_0_2px_white]"
                    style={{ left: `${pin}%` }}
                />
            </div>
            <p className="m-0 text-base-content/70">
                Bracket shows the style range ({lo}–{hi} SRM). Marker shows this beer.
            </p>
        </div>
    );
};

interface VitalStatisticsCardProps {
    abv: number;
    ibu: number;
    /** Null when the beer has no recorded colour; the colour scale is then left out. */
    srm: number | null;
    /** The style's typical ranges; absent when the style has none recorded. */
    profile?: BeerStyleProfile;
}

const VitalStatisticsCard = ({ abv, ibu, srm, profile }: VitalStatisticsCardProps) => (
    <PanelCard title="Vital statistics">
        <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,14rem),1fr))] gap-3">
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
    </PanelCard>
);

export default VitalStatisticsCard;
