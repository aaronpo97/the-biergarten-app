import { FILLER_ORIGIN_NOTE, type FillerBeerStyle } from '../../../utils/filler-beer-styles';
import { tasteAxesFor, type TasteAxis } from '../../../utils/style-taste';
import PanelCard from '../../../../../components/ui/PanelCard';
import { QUIET_BUTTON } from './detail-classes';

interface VitalStatsCardProps {
    style: FillerBeerStyle;
}

const Axis = ({ axis }: { axis: TasteAxis }) => (
    <div className="flex flex-col gap-1">
        <div className="flex flex-wrap items-baseline justify-between gap-1 text-sm">
            <span className="font-bold">{axis.label}</span>
            <span
                className={`text-base-content/70 tabular-nums ${axis.value === null ? '' : 'text-xs'}`}
            >
                {axis.readout}
            </span>
        </div>

        {axis.value === null ? (
            // A plain track with no progress role, so an unmeasured axis is not
            // announced as zero. The readout says "Not measured yet".
            <div className="h-1.5 w-full rounded-box bg-base-300" />
        ) : (
            <progress
                className="progress h-1.5 bg-base-300 progress-primary"
                value={axis.value}
                max={100}
                aria-label={`${axis.label}, ${axis.value} out of 100 between ${axis.lowLabel} and ${axis.highLabel}`}
            />
        )}

        <div className="flex justify-between text-sm text-base-content/70">
            <span>{axis.lowLabel}</span>
            <span>{axis.highLabel}</span>
        </div>
    </div>
);

const VitalStatsCard = ({ style }: VitalStatsCardProps) => (
    <PanelCard title="Vital statistics">
        {tasteAxesFor(style).map((axis) => (
            <Axis key={axis.id} axis={axis} />
        ))}

        <p className="m-0 text-base leading-normal text-base-content/70">
            Each bar sits at the midpoint of this style&apos;s range, measured against the widest
            range any style covers.
        </p>

        {!style.srmSourced && (
            <p className="m-0 text-base leading-normal text-base-content/70">
                The colour range is an estimate from this style&apos;s family. Strength and
                bitterness come from the catalogue.
            </p>
        )}

        <a href="/beer-styles#taste-glossary" className={`${QUIET_BUTTON} self-start`}>
            What these words mean
        </a>

        <p className="m-0 text-base leading-normal">Where it comes from. {FILLER_ORIGIN_NOTE}</p>
    </PanelCard>
);

export default VitalStatsCard;
