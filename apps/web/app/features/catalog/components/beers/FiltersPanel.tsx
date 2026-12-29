interface RangeFieldProps {
    label: string;
    unit: string;
    min: number;
    max: number;
    step: number;
    value: [number, number];
    onChange: (value: [number, number]) => void;
}

const RangeField = ({ label, unit, min, max, step, value, onChange }: RangeFieldProps) => {
    const [lo, hi] = value;

    const handleMin = (next: number) => onChange(next > hi ? [hi, hi] : [next, hi]);
    const handleMax = (next: number) => onChange(next < lo ? [lo, lo] : [lo, next]);

    return (
        <div className="flex flex-col gap-1">
            <div className="flex justify-between text-sm">
                <span>{label}</span>
                <output className="tabular-nums">
                    {lo}
                    {unit}–{hi}
                    {unit}
                </output>
            </div>
            <input
                type="range"
                className="range range-sm"
                min={min}
                max={max}
                step={step}
                value={lo}
                aria-label={`${label}, minimum`}
                onChange={(e) => handleMin(Number(e.target.value))}
            />
            <input
                type="range"
                className="range range-sm"
                min={min}
                max={max}
                step={step}
                value={hi}
                aria-label={`${label}, maximum`}
                onChange={(e) => handleMax(Number(e.target.value))}
            />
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
}: FiltersPanelProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-5">
            <h2 className="card-title text-lg m-0">Filters</h2>

            <div>
                <h3 className="text-xs font-bold uppercase tracking-wide text-base-content/70 mb-2">
                    Style family
                </h3>
                <div className="flex flex-wrap gap-2">
                    {families.map((family) => (
                        <button
                            key={family}
                            type="button"
                            onClick={() => onToggleFamily(family)}
                            aria-pressed={activeFamilies.has(family)}
                            className={`btn btn-xs ${
                                activeFamilies.has(family)
                                    ? 'btn-primary'
                                    : 'btn-outline btn-primary'
                            }`}
                        >
                            {family}
                        </button>
                    ))}
                </div>
            </div>

            <div>
                <h3 className="text-xs font-bold uppercase tracking-wide text-base-content/70 mb-2">
                    <label htmlFor="beer-brewery-filter">Brewery</label>
                </h3>
                <select
                    id="beer-brewery-filter"
                    value={brewery}
                    onChange={(e) => onBreweryChange(e.target.value)}
                    className="select select-sm w-full"
                >
                    <option value="">All breweries</option>
                    {breweries.map((b) => (
                        <option key={b} value={b}>
                            {b}
                        </option>
                    ))}
                </select>
            </div>

            <div>
                <h3 className="text-xs font-bold uppercase tracking-wide text-base-content/70 mb-3">
                    Ranges
                </h3>
                <div className="flex flex-col gap-4">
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
                    />
                </div>
            </div>

            <button type="button" onClick={onClear} className="btn btn-sm btn-ghost self-start">
                Clear all filters
            </button>
        </div>
    </div>
);

export default FiltersPanel;
