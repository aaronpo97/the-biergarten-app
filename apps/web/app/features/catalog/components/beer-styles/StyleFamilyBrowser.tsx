import type { CSSProperties } from 'react';
import { Link } from 'react-router';
import { useExclusiveOpen } from '../../../../hooks/useExclusiveOpen';
import type { BeerStyleFamily, FillerBeerStyle } from '../../utils/filler-beer-styles';
import { srmHex } from '../../utils/srm-colour';
import { formatAbvRange } from '../../utils/style-lookup';
import SectionHeading from './SectionHeading';
import StyleSwatch from './StyleSwatch';

interface StyleFamilyBrowserProps {
    families: { family: BeerStyleFamily; styles: FillerBeerStyle[] }[];
}

// One hard-edged segment for each style, palest first.
const familyStrip = (styles: FillerBeerStyle[]) => {
    const segments = [...styles]
        .sort((a, b) => a.minSrm - b.minSrm)
        .map(
            (style, index) =>
                `${srmHex(style.minSrm)} ${(index / styles.length) * 100}% ${((index + 1) / styles.length) * 100}%`,
        );

    return `linear-gradient(to right, ${segments.join(', ')})`;
};

const StyleFamilyBrowser = ({ families }: StyleFamilyBrowserProps) => {
    const openFamilies = useExclusiveOpen<BeerStyleFamily>(families[0]?.family);

    return (
        <section className="@container flex flex-col gap-4">
            <SectionHeading title="Browse by family">
                Start with a family you like and see its relatives.
            </SectionHeading>

            <div className="flex flex-col gap-2">
                {families.map(({ family, styles }) => (
                    <details
                        key={family}
                        open={openFamilies.isOpen(family)}
                        className="group family-disclosure collapse-arrow collapse bg-base-100 shadow"
                    >
                        <summary
                            onClick={(event) => {
                                // Native <details> toggling is replaced by reducer state.
                                event.preventDefault();
                                openFamilies.toggle(family);
                            }}
                            className="collapse-title flex flex-wrap items-center gap-x-4 gap-y-2"
                        >
                            <span className="font-serif text-xl font-bold">{family}</span>
                            <span className="text-sm text-base-content/70 tabular-nums">
                                {styles.length} styles
                            </span>
                            <span className="ml-auto flex items-center gap-4">
                                <span
                                    aria-hidden="true"
                                    className="block h-2 w-[clamp(4.5rem,18cqw,13.75rem)] rounded-lg transition-[height] duration-300 group-open:h-4 [summary:hover_&]:h-4 motion-reduce:transition-none"
                                    style={{ background: familyStrip(styles) }}
                                />
                            </span>
                        </summary>
                        <ul className="collapse-content m-0 grid list-none grid-cols-[repeat(auto-fill,minmax(min(100%,18.75rem),1fr))] gap-x-6 gap-y-1 px-3">
                            {styles.map((style, index) => (
                                <li
                                    key={style.slug}
                                    className="family-item"
                                    style={{ '--i': index } as CSSProperties}
                                >
                                    <Link
                                        to={`/beer-styles/${style.slug}`}
                                        className="flex min-h-11 items-center gap-3 rounded-field px-2 transition-colors hover:bg-base-content/8"
                                    >
                                        <StyleSwatch
                                            minSrm={style.minSrm}
                                            maxSrm={style.maxSrm}
                                            size="sm"
                                        />
                                        <span className="min-w-0 flex-1">{style.name}</span>
                                        <span className="text-sm whitespace-nowrap text-base-content/70 tabular-nums">
                                            {formatAbvRange(style)}
                                        </span>
                                    </Link>
                                </li>
                            ))}
                        </ul>
                    </details>
                ))}
            </div>
        </section>
    );
};

export default StyleFamilyBrowser;
