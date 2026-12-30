import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import SectionHeading from '../components/beer-styles/SectionHeading';
import StyleFamilyBrowser from '../components/beer-styles/StyleFamilyBrowser';
import StyleLeaderboardRail from '../components/beer-styles/StyleLeaderboardRail';
import StyleSpectrum from '../components/beer-styles/StyleSpectrum';
import TasteGlossary from '../components/beer-styles/TasteGlossary';
import StyleExplorer from '../components/beer-styles/explorer/StyleExplorer';
import RegionStyleSection from '../components/beer-styles/region/RegionStyleSection';
import useRegionSelection from '../hooks/useRegionSelection';
import { FILLER_BEER_STYLES } from '../utils/filler-beer-styles';
import {
    FILLER_CLIMBER_SLUG,
    FILLER_REGION_STATS,
    FILLER_SITE_LEADERBOARD,
    FILLER_STYLE_TOTALS,
    FILLER_TOTAL_LISTINGS,
} from '../utils/filler-style-stats';
import { stylesByFamily, styleBySlug } from '../utils/style-lookup';
import type { Route } from './+types/beer-styles';

export const meta = ({}: Route.MetaArgs) => {
    return [
        { title: 'Beer Styles | The Biergarten App' },
        {
            name: 'description',
            content:
                'Every beer style in the catalogue, ordered by colour, with what each region drinks most.',
        },
    ];
};

const BeerStyles = () => {
    const selection = useRegionSelection(FILLER_REGION_STATS);

    const topEntry = FILLER_SITE_LEADERBOARD[0] ?? null;
    const topStyle = topEntry ? styleBySlug(topEntry.slug) : null;

    const climberEntry =
        FILLER_SITE_LEADERBOARD.find((entry) => entry.slug === FILLER_CLIMBER_SLUG) ?? topEntry;
    const climberStyle = climberEntry ? styleBySlug(climberEntry.slug) : null;

    const regionTop = selection.region?.styles[0] ?? null;
    const regionTopStyle = regionTop ? styleBySlug(regionTop.slug) : null;

    return (
        <div className="min-h-dvh bg-base-200 px-[clamp(1rem,2.6vw,1.25rem)] pt-[clamp(1.25rem,4vw,2rem)] pb-[clamp(2.5rem,8vw,4rem)] text-base-content tablet:max-lg:px-8">
            <div className="mx-auto flex max-w-[77rem] flex-col gap-4">
                <header className="flex flex-col gap-2">
                    <h1 className="m-0 mb-1 font-serif text-hero text-balance">Beer styles</h1>
                    <p className="m-0 max-w-[35rem] text-base-content/70">
                        All {FILLER_BEER_STYLES.length} styles in the catalogue, from a 0.5% Russian
                        kvass to a 14% Belgian quadrupel. Start with the colour chart, then narrow
                        down to what you feel like drinking.
                    </p>
                </header>

                <StyleSpectrum styles={FILLER_BEER_STYLES} />

                <SectionHeading title="What people are listing">
                    <span className="text-sm tabular-nums">
                        Across {FILLER_TOTAL_LISTINGS.toLocaleString('en-US')} beers on the site
                    </span>
                </SectionHeading>
                {topEntry && topStyle && climberEntry && climberStyle && (
                    <StyleLeaderboardRail
                        mostListed={{ style: topStyle, beerCount: topEntry.beerCount }}
                        regional={
                            selection.region && regionTop && regionTopStyle
                                ? {
                                      style: regionTopStyle,
                                      beerCount: regionTop.beerCount,
                                      regionLabel: selection.region.regionName,
                                  }
                                : null
                        }
                        regionPending={selection.pending}
                        climber={{
                            style: climberStyle,
                            beerCount: climberEntry.beerCount,
                            rankChange: climberEntry.rankChange,
                        }}
                    />
                )}

                <RegionStyleSection regions={FILLER_REGION_STATS} selection={selection} />

                <StyleExplorer styles={FILLER_BEER_STYLES} totals={FILLER_STYLE_TOTALS} />

                <StyleFamilyBrowser families={stylesByFamily()} />

                <TasteGlossary />
            </div>
        </div>
    );
};

export default BeerStyles;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
