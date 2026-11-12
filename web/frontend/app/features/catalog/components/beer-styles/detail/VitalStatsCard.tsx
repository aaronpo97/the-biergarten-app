import { FILLER_ORIGIN_NOTE, type FillerBeerStyle } from '../../../utils/filler-beer-styles';
import { tasteAxesFor, type TasteAxis } from '../../../utils/style-taste';
import PanelCard from '../../../../../components/ui/PanelCard';

interface VitalStatsCardProps {
    style: FillerBeerStyle;
}

const Axis = ({ axis }: { axis: TasteAxis }) => (
    <div className="flex flex-col gap-1.5">
        <div className="flex items-baseline justify-between gap-3">
            <span className="font-semibold">{axis.label}</span>
            <span className="text-sm text-base-content/70 tabular-nums">{axis.readout}</span>
        </div>

        {axis.value === null ? (
            // An unmeasured axis gets a dashed, empty track rather than a bar at
            // zero, which would read as "not at all sweet".
            <div className="h-2 w-full rounded-selector border border-dashed border-base-content/30" />
        ) : (
            <progress
                className="progress progress-primary h-2"
                value={axis.value}
                max={100}
                aria-label={`${axis.label}, ${axis.value} out of 100 between ${axis.lowLabel} and ${axis.highLabel}`}
            />
        )}

        <div className="flex justify-between text-xs text-base-content/70">
            <span>{axis.lowLabel}</span>
            <span>{axis.highLabel}</span>
        </div>
    </div>
);

const VitalStatsCard = ({ style }: VitalStatsCardProps) => (
    <PanelCard title="Vital statistics">
        <div className="flex flex-col gap-4">
            {tasteAxesFor(style).map((axis) => (
                <Axis key={axis.id} axis={axis} />
            ))}
        </div>

        <p className="m-0 text-xs text-base-content/70">
            Each bar sits at the midpoint of this style&apos;s range, measured against the widest
            range any style covers.{' '}
            <a href="/beer-styles#taste-glossary" className="link link-primary">
                What these words mean
            </a>
        </p>

        {!style.srmSourced && (
            <p className="m-0 text-xs text-base-content/70">
                The colour range is an estimate from this style&apos;s family. Strength and
                bitterness come from the catalogue.
            </p>
        )}

        <div className="border-t border-base-300 pt-3">
            <p className="m-0 text-sm text-base-content/70">
                <span className="font-semibold text-base-content">Where it comes from.</span>{' '}
                {FILLER_ORIGIN_NOTE}
            </p>
        </div>
    </PanelCard>
);

export default VitalStatsCard;
