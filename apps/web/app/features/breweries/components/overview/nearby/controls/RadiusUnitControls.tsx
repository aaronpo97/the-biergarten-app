import { formatDistance, type DistanceUnit } from '../../../../utils/distance';

const MIN_RADIUS_KM = 10;
const MAX_RADIUS_KM = 300;
const RADIUS_STEP_KM = 10;

interface RadiusUnitControlsProps {
    radiusKm: number;
    unit: DistanceUnit;
    onRadiusChange: (event: React.ChangeEvent<HTMLInputElement>) => void;
    onSelectKm: () => void;
    onSelectMi: () => void;
}

const RadiusUnitControls = ({
    radiusKm,
    unit,
    onRadiusChange,
    onSelectKm,
    onSelectMi,
}: RadiusUnitControlsProps) => {
    return (
        <div className="flex flex-col gap-2 text-sm">
            <div className="flex flex-wrap items-center justify-between gap-2">
                <span className="text-base-content/70">Search radius</span>
                <div className="flex items-center gap-2">
                    <span className="font-semibold">{formatDistance(radiusKm * 1000, unit)}</span>
                    <div className="join">
                        <button
                            type="button"
                            onClick={onSelectKm}
                            aria-pressed={unit === 'km'}
                            className={`btn btn-xs join-item ${unit === 'km' ? 'btn-primary btn-active' : ''}`}
                        >
                            km
                        </button>
                        <button
                            type="button"
                            onClick={onSelectMi}
                            aria-pressed={unit === 'mi'}
                            className={`btn btn-xs join-item ${unit === 'mi' ? 'btn-primary btn-active' : ''}`}
                        >
                            mi
                        </button>
                    </div>
                </div>
            </div>
            <input
                type="range"
                aria-label="Search radius"
                min={MIN_RADIUS_KM}
                max={MAX_RADIUS_KM}
                step={RADIUS_STEP_KM}
                value={radiusKm}
                onChange={onRadiusChange}
                className="range range-primary range-xs w-full"
            />
        </div>
    );
};

export default RadiusUnitControls;
