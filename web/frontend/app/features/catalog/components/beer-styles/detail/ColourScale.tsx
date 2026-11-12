import { MAX_SRM, srmHex, srmName } from '../../../utils/srm-colour';

interface ColourScaleProps {
    minSrm: number;
    maxSrm: number;
}

const ColourScale = ({ minSrm, maxSrm }: ColourScaleProps) => {
    const span = MAX_SRM - 1;
    const left = ((minSrm - 1) / span) * 100;
    const width = Math.max(((maxSrm - minSrm) / span) * 100, 2);

    // `block w-full` overrides daisyUI, which styles any `figure` inside a card as
    // a centring flex container for images and would collapse this to zero width.
    return (
        <figure className="m-0 block w-full">
            <div className="relative h-16 overflow-hidden rounded-box ring-1 ring-base-content/15 ring-inset sm:h-20">
                <div className="flex h-full" aria-hidden="true">
                    {Array.from({ length: MAX_SRM }, (_, index) => (
                        <span
                            key={index}
                            className="flex-1"
                            style={{ background: srmHex(index + 1) }}
                        />
                    ))}
                </div>
                <div
                    role="img"
                    aria-label={`This style covers ${minSrm} to ${maxSrm} SRM, ${srmName(maxSrm).toLowerCase()}, on a scale running from 1 to ${MAX_SRM}`}
                    className="absolute inset-y-0 rounded-selector ring-3 ring-base-100 ring-inset outline-2 outline-base-content"
                    style={{ left: `${left}%`, width: `${width}%` }}
                />
            </div>
            <figcaption className="mt-2 flex flex-wrap items-baseline justify-between gap-x-4 gap-y-1 text-sm text-base-content/70">
                <span>
                    <span className="font-semibold text-base-content">{srmName(maxSrm)}</span>
                    <span className="ml-2 tabular-nums">
                        {minSrm}–{maxSrm} SRM
                    </span>
                </span>
                <span className="tabular-nums">Scale runs 1 to {MAX_SRM}</span>
            </figcaption>
        </figure>
    );
};

export default ColourScale;
