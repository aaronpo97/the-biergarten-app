import { data, Link } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { QUIET_BUTTON } from '../components/beer-styles/detail/detail-classes';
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
            {/* The card padding of the design is 16px at every width; PanelCard adds more. */}
            <div className="px-[clamp(1rem,2.6vw,1.25rem)] pt-[clamp(1.25rem,4vw,2rem)] pb-[clamp(2.5rem,8vw,4rem)] **:[.card-body]:p-4 tablet:max-lg:px-8">
                <div className="mx-auto flex max-w-308 flex-col gap-6">
                    <Link to="/beer-styles" className={`${QUIET_BUTTON} gap-1.5 self-start pl-2`}>
                        <svg
                            viewBox="0 0 24 24"
                            className="size-4"
                            fill="none"
                            stroke="currentColor"
                            strokeWidth="2.5"
                            strokeLinecap="round"
                            strokeLinejoin="round"
                            aria-hidden="true"
                        >
                            <path d="M15 6l-6 6 6 6" />
                        </svg>
                        Back to beer styles
                    </Link>

                    <div className="flex flex-wrap items-start gap-3">
                        <div className="flex min-w-0 grow-999 basis-[min(100%,30rem)] flex-col gap-3 tablet:max-lg:basis-100">
                            <StyleHeaderCard
                                style={style}
                                beerCount={FILLER_STYLE_TOTALS[style.slug]}
                            />
                            <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,20rem),1fr))] items-start gap-5">
                                <StyleBeersCard beers={FILLER_STYLE_BEERS} styleName={style.name} />
                                <StyleBreweriesCard
                                    breweries={FILLER_STYLE_BREWERIES}
                                    styleName={style.name}
                                />
                            </div>
                        </div>

                        <div className="flex min-w-0 grow basis-85 flex-col gap-3">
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
        </div>
    );
};

export default BeerStyleDetail;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
