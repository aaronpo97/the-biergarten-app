import { MAX_SRM, srmHex, srmName } from '../../../utils/srm-colour';

interface ColourScaleProps {
    minSrm: number;
    maxSrm: number;
}

const ColourScale = ({ minSrm, maxSrm }: ColourScaleProps) => {
    // One cell for each SRM value, so the bracket covers the cells from minSrm to maxSrm.
    const left = ((minSrm - 1) / MAX_SRM) * 100;
    const width = ((maxSrm - minSrm + 1) / MAX_SRM) * 100;

    // `block w-full` overrides daisyUI, which styles any `figure` inside a card as
    // a centring flex container for images and would collapse this to zero width.
    return (
        <figure className="m-0 block w-full">
            <div className="relative h-18 overflow-hidden rounded-[0.625rem]">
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
                    // The beer colours do not change with the theme, so the ring does not either.
                    className="absolute inset-y-0 rounded-field border-2 border-white outline-1 -outline-offset-3 outline-black"
                    style={{ left: `${left}%`, width: `${width}%` }}
                />
            </div>
            <figcaption className="mt-3 flex flex-wrap justify-between gap-2 text-xs text-base-content/70">
                <span className="tabular-nums">
                    {srmName(maxSrm)} · {minSrm}–{maxSrm} SRM
                </span>
                <span className="tabular-nums">Scale runs 1 to {MAX_SRM}</span>
            </figcaption>
        </figure>
    );
};

export default ColourScale;
