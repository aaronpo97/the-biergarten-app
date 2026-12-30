import { useState } from 'react';
import { Link } from 'react-router';
import useMediaQuery from '../../../../hooks/useMediaQuery';
import type { FillerBeerStyle } from '../../utils/filler-beer-styles';
import { MAX_SRM, srmGradient, srmName } from '../../utils/srm-colour';
import { formatSrmRange, midSrm } from '../../utils/style-lookup';
import { TABLET_UP_QUERY } from '../../../../utils/breakpoints';

interface StyleSpectrumProps {
    styles: FillerBeerStyle[];
}

const StyleSpectrum = ({ styles }: StyleSpectrumProps) => {
    const interactive = useMediaQuery(TABLET_UP_QUERY);
    const [activeSlug, setActiveSlug] = useState<string | null>(null);

    const ordered = [...styles].sort((a, b) => midSrm(a) - midSrm(b));
    const active = ordered.find((style) => style.slug === activeSlug) ?? null;

    return (
        <figure className="m-0">
            <div
                className="flex h-24 w-full gap-px overflow-hidden rounded-[0.625rem]"
                aria-hidden={interactive ? undefined : 'true'}
            >
                {ordered.map((style) =>
                    interactive ? (
                        <Link
                            key={style.slug}
                            to={`/beer-styles/${style.slug}`}
                            aria-label={`${style.name}, ${srmName(style.maxSrm).toLowerCase()}`}
                            className="min-w-0 flex-1 transition-[flex-grow] duration-200 hover:flex-grow-[3] focus-visible:z-10 focus-visible:flex-grow-[3] focus-visible:outline-2 focus-visible:outline-offset-0 focus-visible:outline-base-content"
                            style={{ background: srmGradient(style.minSrm, style.maxSrm) }}
                            onMouseEnter={() => setActiveSlug(style.slug)}
                            onMouseLeave={() => setActiveSlug(null)}
                            onFocus={() => setActiveSlug(style.slug)}
                            onBlur={() => setActiveSlug(null)}
                        />
                    ) : (
                        <span
                            key={style.slug}
                            className="min-w-0 flex-1"
                            style={{ background: srmGradient(style.minSrm, style.maxSrm) }}
                        />
                    ),
                )}
            </div>

            <figcaption className="mt-4 flex min-h-6 flex-wrap items-center justify-between gap-2 text-base-content/70">
                {active ? (
                    <span className="font-semibold text-base-content">
                        {active.name}
                        <span className="ml-2 font-normal text-base-content/70 tabular-nums">
                            {formatSrmRange(active)}
                        </span>
                    </span>
                ) : (
                    <span>
                        {styles.length} styles, palest to darkest.
                        {interactive && ' Pick a colour to meet the beer.'}
                    </span>
                )}
                <span className="text-xs tabular-nums">Straw to black, 1 to {MAX_SRM} SRM</span>
            </figcaption>
        </figure>
    );
};

export default StyleSpectrum;
