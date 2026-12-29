import { Link } from 'react-router';
import { useExclusiveOpen } from '../../../../hooks/useExclusiveOpen';
import type { BeerStyleFamily, FillerBeerStyle } from '../../utils/filler-beer-styles';
import { formatAbvRange } from '../../utils/style-lookup';
import StyleSwatch from './StyleSwatch';

interface StyleFamilyBrowserProps {
    families: { family: BeerStyleFamily; styles: FillerBeerStyle[] }[];
}

const StyleFamilyBrowser = ({ families }: StyleFamilyBrowserProps) => {
    const openFamilies = useExclusiveOpen<BeerStyleFamily>(families[0]?.family);

    return (
        <section className="mx-auto max-w-7xl px-5 pt-11">
            <div className="mb-3.5 flex flex-wrap items-baseline justify-between gap-x-4 gap-y-2">
                <h2 className="m-0 font-serif text-section">Browse by family</h2>
                <p className="m-0 text-sm text-base-content/70">
                    Styles grouped by how they are brewed and where they came from
                </p>
            </div>

            <div className="flex flex-col gap-2">
                {families.map(({ family, styles }) => (
                    <details
                        key={family}
                        open={openFamilies.isOpen(family)}
                        className="collapse-arrow collapse bg-base-100 shadow"
                    >
                        <summary
                            onClick={(event) => {
                                // Native <details> toggling is replaced by reducer state.
                                event.preventDefault();
                                openFamilies.toggle(family);
                            }}
                            className="collapse-title flex items-baseline gap-3 font-serif text-lg"
                        >
                            {family}
                            <span className="text-sm font-sans text-base-content/70 tabular-nums">
                                {styles.length} styles
                            </span>
                        </summary>
                        <div className="collapse-content">
                            <ul className="m-0 grid list-none grid-cols-1 gap-x-6 gap-y-1 p-0 sm:grid-cols-2 lg:grid-cols-3">
                                {styles.map((style) => (
                                    <li key={style.slug}>
                                        <Link
                                            to={`/beer-styles/${style.slug}`}
                                            className="flex min-h-11 items-center gap-2.5 rounded-field px-1 hover:bg-base-200"
                                        >
                                            <StyleSwatch
                                                minSrm={style.minSrm}
                                                maxSrm={style.maxSrm}
                                                size="sm"
                                            />
                                            <span className="grow truncate">{style.name}</span>
                                            <span className="shrink-0 text-sm text-base-content/70 tabular-nums">
                                                {formatAbvRange(style)}
                                            </span>
                                        </Link>
                                    </li>
                                ))}
                            </ul>
                        </div>
                    </details>
                ))}
            </div>
        </section>
    );
};

export default StyleFamilyBrowser;
