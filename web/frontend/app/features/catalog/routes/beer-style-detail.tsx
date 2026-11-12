import { data, Link } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import PairingsCard from '../components/beer-styles/detail/PairingsCard';
import RelatedStylesCard from '../components/beer-styles/detail/RelatedStylesCard';
import StyleBeersCard from '../components/beer-styles/detail/StyleBeersCard';
import StyleBreweriesCard from '../components/beer-styles/detail/StyleBreweriesCard';
import StyleHeaderCard from '../components/beer-styles/detail/StyleHeaderCard';
import VitalStatsCard from '../components/beer-styles/detail/VitalStatsCard';
import { FILLER_PAIRINGS, FILLER_SERVING_NOTE } from '../utils/filler-beer-styles';
import { FILLER_STYLE_BEERS, FILLER_STYLE_BREWERIES } from '../utils/filler-style-detail';
import { FILLER_STYLE_TOTALS } from '../utils/filler-style-stats';
import { relatedStyles, styleBySlug } from '../utils/style-lookup';
import type { Route } from './+types/beer-style-detail';

export const meta = ({ loaderData }: Route.MetaArgs) => {
    const name = loaderData?.style.name ?? 'Beer style';

    return [
        { title: `${name} | The Biergarten App` },
        {
            name: 'description',
            content: loaderData
                ? `${name}: strength, bitterness, colour, and the beers brewed to this style.`
                : 'Learn about a beer style on The Biergarten App.',
        },
    ];
};

export const loader = ({ params }: Route.LoaderArgs) => {
    const style = styleBySlug(params.styleName);

    if (!style) {
        throw data('Beer style not found.', { status: 404, statusText: 'Not Found' });
    }

    return { style, related: relatedStyles(style) };
};

const BeerStyleDetail = ({ loaderData }: Route.ComponentProps) => {
    const { style, related } = loaderData;

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="mx-auto max-w-7xl px-5 pt-6 pb-16 sm:pt-10">
                <Link
                    to="/beer-styles"
                    className="link link-hover -ml-1 mb-2 inline-flex min-h-11 items-center px-1 text-sm text-base-content/70 sm:mb-4"
                >
                    &larr; Back to beer styles
                </Link>

                <div className="grid grid-cols-1 items-start gap-5 lg:grid-cols-[1fr_23rem]">
                    <div className="flex flex-col gap-5">
                        <StyleHeaderCard
                            style={style}
                            beerCount={FILLER_STYLE_TOTALS[style.slug]}
                        />
                        <StyleBeersCard beers={FILLER_STYLE_BEERS} styleName={style.name} />
                        <StyleBreweriesCard
                            breweries={FILLER_STYLE_BREWERIES}
                            styleName={style.name}
                        />
                    </div>

                    <div className="flex flex-col gap-5">
                        <VitalStatsCard style={style} />
                        <PairingsCard
                            pairings={FILLER_PAIRINGS}
                            servingNote={FILLER_SERVING_NOTE}
                        />
                        <RelatedStylesCard styles={related} family={style.family} />
                    </div>
                </div>
            </div>
        </div>
    );
};

export default BeerStyleDetail;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
