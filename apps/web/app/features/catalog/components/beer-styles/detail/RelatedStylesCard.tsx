import { Link } from 'react-router';
import type { FillerBeerStyle } from '../../../utils/filler-beer-styles';
import { formatAbvRange } from '../../../utils/style-lookup';
import StyleSwatch from '../StyleSwatch';
import PanelCard from '../../../../../components/ui/PanelCard';

interface RelatedStylesCardProps {
    styles: FillerBeerStyle[];
    family: string;
}

const RelatedStylesCard = ({ styles, family }: RelatedStylesCardProps) => (
    <PanelCard title="If you like this" aside={family}>
        {styles.length === 0 ? (
            <p className="m-0 text-sm text-base-content/70">
                Nothing else in the catalogue is brewed quite like it.
            </p>
        ) : (
            <ul className="m-0 flex list-none flex-col p-0">
                {styles.map((style) => (
                    <li key={style.slug}>
                        <Link
                            to={`/beer-styles/${style.slug}`}
                            className="flex min-h-8 flex-wrap items-center gap-2 rounded-field text-sm hover:bg-base-200 pointer-coarse:min-h-11"
                        >
                            <StyleSwatch minSrm={style.minSrm} maxSrm={style.maxSrm} size="sm" />
                            <span className="min-w-0 truncate">{style.name}</span>
                            <span className="shrink-0 text-xs text-base-content/70 tabular-nums">
                                {formatAbvRange(style)}
                            </span>
                        </Link>
                    </li>
                ))}
            </ul>
        )}
    </PanelCard>
);

export default RelatedStylesCard;
