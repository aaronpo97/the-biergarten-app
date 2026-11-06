import { data } from 'react-router';
import { getBreweries, type Brewery } from '../../breweries/breweries.server';
import { getOptionalAuth, setCookieHeaders } from '../../auth/auth.server';
import ClosingCta from '../components/sections/ClosingCta/ClosingCta';
import FeatureHighlights from '../components/sections/FeatureHighlights/FeatureHighlights';
import HeroSection from '../components/sections/HeroSection/HeroSection';
import LandingFooter from '../components/sections/LandingFooter/LandingFooter';
import PartnerBreweries from '../components/sections/PartnerBreweries/PartnerBreweries';
import ThemeTryOut from '../components/interactive/ThemeTryOut/ThemeTryOut';
import type { Route } from './+types/home';

const PARTNER_BREWERY_COUNT = 3;

export const meta = ({}: Route.MetaArgs) => [
    { title: 'The Biergarten App' },
    {
        name: 'description',
        content:
            'Browse our partner breweries, see what they pour, and keep track of the beers you have tried.',
    },
];

export const loader = async ({ request }: Route.LoaderArgs) => {
    const { auth, setCookie } = await getOptionalAuth(request);

    // The rest of the landing page stands on its own, so a brewery service
    // outage degrades to the empty state instead of an error page.
    let recentBreweries: Brewery[];
    try {
        recentBreweries = await getBreweries(PARTNER_BREWERY_COUNT, 0);
    } catch {
        recentBreweries = [];
    }

    return data({ isAuthenticated: auth !== null, recentBreweries }, setCookieHeaders(setCookie));
};

const Home = ({ loaderData }: Route.ComponentProps) => {
    const { isAuthenticated, recentBreweries } = loaderData;

    return (
        <main className="bg-base-200 text-base-content">
            <HeroSection />
            <FeatureHighlights />
            <PartnerBreweries breweries={recentBreweries} />
            <ThemeTryOut />
            <ClosingCta />
            <LandingFooter isAuthenticated={isAuthenticated} />
        </main>
    );
};

export default Home;
