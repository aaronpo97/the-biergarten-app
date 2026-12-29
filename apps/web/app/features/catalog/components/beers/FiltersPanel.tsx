import type { PointerEvent } from 'react';
import { srmHex } from '../../utils/srm-colour';

interface RangeFieldProps {
    label: string;
    unit: string;
    min: number;
    max: number;
    step: number;
    value: [number, number];
    onChange: (value: [number, number]) => void;
    /** CSS background of the track. The default marks the selected part. */
    trackBackground?: string;
}

// Two native inputs share one track. Only the thumbs take the pointer, so both stay draggable.
const THUMB_INPUT = [
    'pointer-events-none absolute inset-0 m-0 h-6 w-full appearance-none bg-transparent outline-none',
    '[&::-webkit-slider-thumb]:pointer-events-auto [&::-webkit-slider-thumb]:appearance-none',
    '[&::-webkit-slider-thumb]:size-5 [&::-webkit-slider-thumb]:cursor-pointer [&::-webkit-slider-thumb]:rounded-full',
    '[&::-webkit-slider-thumb]:border-2 [&::-webkit-slider-thumb]:border-solid [&::-webkit-slider-thumb]:border-primary [&::-webkit-slider-thumb]:bg-base-100',
    '[&::-moz-range-thumb]:pointer-events-auto [&::-moz-range-thumb]:box-border [&::-moz-range-thumb]:size-5 [&::-moz-range-thumb]:cursor-pointer',
    '[&::-moz-range-thumb]:rounded-full [&::-moz-range-thumb]:border-2 [&::-moz-range-thumb]:border-solid [&::-moz-range-thumb]:border-primary [&::-moz-range-thumb]:bg-base-100',
    'focus-visible:[&::-webkit-slider-thumb]:outline-2 focus-visible:[&::-webkit-slider-thumb]:outline-offset-2 focus-visible:[&::-webkit-slider-thumb]:outline-primary',
    'focus-visible:[&::-moz-range-thumb]:outline-2 focus-visible:[&::-moz-range-thumb]:outline-offset-2 focus-visible:[&::-moz-range-thumb]:outline-primary',
    'pointer-coarse:[&::-webkit-slider-thumb]:size-6 pointer-coarse:[&::-moz-range-thumb]:size-6',
].join(' ');

const RangeField = ({
    label,
    unit,
    min,
    max,
    step,
    value,
    onChange,
    trackBackground,
}: RangeFieldProps) => {
    const [lo, hi] = value;
    const percent = (n: number) => ((n - min) / (max - min)) * 100;

    const handleMin = (next: number) => onChange(next > hi ? [hi, hi] : [next, hi]);
    const handleMax = (next: number) => onChange(next < lo ? [lo, lo] : [lo, next]);

    /** Moves the nearer thumb to the pressed point of the track. */
    const handleTrack = (event: PointerEvent<HTMLDivElement>) => {
        if (event.target instanceof HTMLInputElement) return;
        const { left, width } = event.currentTarget.getBoundingClientRect();
        const ratio = Math.min(Math.max((event.clientX - left) / width, 0), 1);
        // Rounding twice keeps a 0.1 step from showing as 5.800000000000001.
        const next = Number((Math.round((min + ratio * (max - min)) / step) * step).toFixed(2));
        if (Math.abs(next - lo) < Math.abs(next - hi)) handleMin(next);
        else handleMax(next);
    };

    return (
        <div className="flex min-w-0 flex-col gap-1">
            <span className="text-sm font-semibold">{label}</span>
            {/* The inputs let the pointer through, so a press on the track lands here. */}
            <div className="relative h-6 cursor-pointer" onPointerDown={handleTrack}>
                <div
                    className="absolute inset-x-2.5 top-2.5 h-1 rounded-full"
                    style={{
                        background:
                            trackBackground ??
                            `linear-gradient(to right, var(--color-base-300) ${percent(lo)}%, var(--color-primary) ${percent(lo)}% ${percent(hi)}%, var(--color-base-300) ${percent(hi)}%)`,
                    }}
                />
                <input
                    type="range"
                    // On the right half the minimum thumb goes on top, so it can leave the maximum.
                    className={`${THUMB_INPUT} ${percent(lo) > 50 ? 'z-10' : ''}`}
                    min={min}
                    max={max}
                    step={step}
                    value={lo}
                    aria-label={`${label}, minimum`}
                    aria-valuetext={`${lo}${unit}`}
                    onChange={(e) => handleMin(Number(e.target.value))}
                />
                <input
                    type="range"
                    className={THUMB_INPUT}
                    min={min}
                    max={max}
                    step={step}
                    value={hi}
                    aria-label={`${label}, maximum`}
                    aria-valuetext={`${hi}${unit}`}
                    onChange={(e) => handleMax(Number(e.target.value))}
                />
            </div>
            <div className="flex justify-between text-xs text-base-content/70 tabular-nums">
                <span>
                    {lo}
                    {unit}
                </span>
                <span>
                    {hi}
                    {unit}
                </span>
            </div>
        </div>
    );
};

interface FiltersPanelProps {
    families: string[];
    activeFamilies: Set<string>;
    onToggleFamily: (family: string) => void;
    breweries: string[];
    brewery: string;
    onBreweryChange: (brewery: string) => void;
    abv: [number, number];
    abvBounds: [number, number];
    onAbvChange: (value: [number, number]) => void;
    ibu: [number, number];
    ibuBounds: [number, number];
    onIbuChange: (value: [number, number]) => void;
    srm: [number, number];
    srmBounds: [number, number];
    onSrmChange: (value: [number, number]) => void;
    onClear: () => void;
}

const FiltersPanel = ({
    families,
    activeFamilies,
    onToggleFamily,
    breweries,
    brewery,
    onBreweryChange,
    abv,
    abvBounds,
    onAbvChange,
    ibu,
    ibuBounds,
    onIbuChange,
    srm,
    srmBounds,
    onSrmChange,
    onClear,
}: FiltersPanelProps) => {
    const ranges = (
        <div className="flex flex-col gap-3">
            <RangeField
                label="Alcohol by volume"
                unit="%"
                min={abvBounds[0]}
                max={abvBounds[1]}
                step={0.1}
                value={abv}
                onChange={onAbvChange}
            />
            <RangeField
                label="Bitterness"
                unit=" IBU"
                min={ibuBounds[0]}
                max={ibuBounds[1]}
                step={1}
                value={ibu}
                onChange={onIbuChange}
            />
            <RangeField
                label="Colour"
                unit=" SRM"
                min={srmBounds[0]}
                max={srmBounds[1]}
                step={1}
                value={srm}
                onChange={onSrmChange}
                trackBackground={`linear-gradient(to right, ${[0, 0.25, 0.5, 0.75, 1]
                    .map((t) => srmHex(srmBounds[0] + t * (srmBounds[1] - srmBounds[0])))
                    .join(', ')})`}
            />
        </div>
    );

    return (
        <div className="card bg-base-100 shadow-sm">
            <div className="card-body gap-3 p-4">
                <h2 className="card-title text-lg leading-tight m-0">Filters</h2>

                <p className="text-sm text-base-content/70 m-0">Style family</p>
                <div className="flex flex-wrap gap-2">
                    {families.map((family) => (
                        <button
                            key={family}
                            type="button"
                            onClick={() => onToggleFamily(family)}
                            aria-pressed={activeFamilies.has(family)}
                            className={`btn btn-xs font-normal ${
                                activeFamilies.has(family)
                                    ? 'btn-primary'
                                    : 'border-base-300 bg-base-300'
                            }`}
                        >
                            {family}
                        </button>
                    ))}
                </div>

                <div className="flex flex-col gap-1">
                    <label htmlFor="beer-brewery-filter" className="text-sm font-semibold">
                        Brewery
                    </label>
                    <select
                        id="beer-brewery-filter"
                        value={brewery}
                        onChange={(e) => onBreweryChange(e.target.value)}
                        className="select w-full text-base [--size:2.25rem]"
                    >
                        <option value="">All breweries</option>
                        {breweries.map((b) => (
                            <option key={b} value={b}>
                                {b}
                            </option>
                        ))}
                    </select>
                </div>

                {/* Phones fold the ranges away; wider screens show them open. */}
                <details className="tablet:hidden">
                    <summary className="cursor-pointer text-sm font-semibold leading-9">
                        Ranges
                    </summary>
                    <div className="pt-1">{ranges}</div>
                </details>
                <div className="flex flex-col gap-3 max-tablet:hidden">
                    <p className="text-sm text-base-content/70 m-0">Ranges</p>
                    {ranges}
                </div>

                <button
                    type="button"
                    onClick={onClear}
                    className="btn btn-sm btn-ghost [--size:2.25rem]"
                >
                    Clear all filters
                </button>
            </div>
        </div>
    );
};

export default FiltersPanel;
