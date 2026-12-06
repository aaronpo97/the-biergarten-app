import { useRef, useState } from 'react';
import { data, Link } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { showErrorToast, showSuccessToast } from '../../../components/ui/toast/toast';
import { getOptionalAuth, setCookieHeaders } from '../../auth/auth.server';
import { requireLoggedIn } from '../utils/require-logged-in';
import {
    FILLER_BEERS,
    getBeerFamily,
    getBreweryPlace,
    getStyleProfile,
    isFullBeer,
} from '../utils/filler-beers';
import type { BeerCheckIn, BeerComment } from '../components/beers/types';
import BeerHeroCard from '../components/beers/detail/BeerHeroCard';
import VitalStatisticsCard from '../components/beers/detail/VitalStatisticsCard';
import TastingNotesCard from '../components/beers/detail/TastingNotesCard';
import CommentsCard from '../components/beers/detail/CommentsCard';
import RelatedBeersCard from '../components/beers/detail/RelatedBeersCard';
import RatingsCard from '../components/beers/detail/RatingsCard';
import ActivityCard from '../components/beers/detail/ActivityCard';
import AvailabilityCard from '../components/beers/detail/AvailabilityCard';
import WhereToFindItCard from '../components/beers/detail/WhereToFindItCard';
import CheckInModal, { type CheckInPayload } from '../components/beers/detail/CheckInModal';
import type { Route } from './+types/beer-detail';

export const meta = ({}: Route.MetaArgs) => [
    { title: 'Beer | The Biergarten App' },
    {
        name: 'description',
        content: 'See tasting notes, ratings, and where to find this beer on The Biergarten App.',
    },
];

export const loader = async ({ request, params }: Route.LoaderArgs) => {
    const { auth, setCookie } = await getOptionalAuth(request);
    const beer = FILLER_BEERS.find((b) => b.id === params.id);

    if (!beer) {
        throw data('Beer not found.', { status: 404, statusText: 'Not Found' });
    }

    return data(
        { beer, loggedIn: auth !== null, username: auth?.username ?? null },
        setCookieHeaders(setCookie),
    );
};

const initials = (username: string) => username.slice(0, 2).toUpperCase();

const BeerDetail = ({ loaderData }: Route.ComponentProps) => {
    const { beer, loggedIn, username } = loaderData;
    const full = isFullBeer(beer) ? beer : null;

    const [wantToTry, setWantToTry] = useState(false);
    const [comments, setComments] = useState<BeerComment[]>(full?.comments ?? []);
    const [activity, setActivity] = useState<BeerCheckIn[]>(full?.activity ?? []);
    const [ratingStats, setRatingStats] = useState({
        avgRating: beer.avgRating,
        ratingCount: beer.ratingCount,
        histogram: full?.ratingHistogram,
    });
    const checkInDialogRef = useRef<HTMLDialogElement>(null);

    const handleToggleWantToTry = () => {
        if (!requireLoggedIn(loggedIn, 'Sign in to save beers to your want-to-try list.')) return;
        setWantToTry((prev) => !prev);
        showSuccessToast(wantToTry ? 'Removed from your list.' : 'Added to your want-to-try list.');
    };

    const handleShare = () => {
        const url = window.location.href;
        if (!navigator.clipboard) {
            showErrorToast('Copy this page address from your browser bar.');
            return;
        }
        navigator.clipboard
            .writeText(url)
            .then(() => showSuccessToast('Link copied.'))
            .catch(() => showErrorToast('Copy this page address from your browser bar.'));
    };

    const handleCheckIn = () => {
        if (!requireLoggedIn(loggedIn, 'Sign in to check in a beer.')) return;
        checkInDialogRef.current?.showModal();
    };

    const handleCheckInSubmit = (payload: CheckInPayload) => {
        setActivity((prev) => [
            {
                id: crypto.randomUUID(),
                user: username ?? 'You',
                initials: username ? initials(username) : 'YO',
                rating: payload.rating,
                time: 'Just now',
                format: payload.format,
                venue: payload.venue,
                note: payload.note || undefined,
            },
            ...prev,
        ]);
        setRatingStats((prev) => {
            const ratingCount = prev.ratingCount + 1;
            const avgRating = (prev.avgRating * prev.ratingCount + payload.rating) / ratingCount;
            const starIndex = 5 - Math.min(5, Math.max(1, Math.round(payload.rating)));
            const histogram = prev.histogram
                ? (prev.histogram.map((count, i) => (i === starIndex ? count + 1 : count)) as [
                      number,
                      number,
                      number,
                      number,
                      number,
                  ])
                : undefined;
            return { avgRating, ratingCount, histogram };
        });
        checkInDialogRef.current?.close();
        showSuccessToast('Check-in saved. Your rating is included in the totals.');
    };

    const handleAddComment = (text: string) => {
        setComments((prev) => [
            {
                id: crypto.randomUUID(),
                user: username ?? 'You',
                initials: username ? initials(username) : 'YO',
                time: 'Just now',
                text,
            },
            ...prev,
        ]);
    };

    const family = getBeerFamily(beer.style);

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="mx-auto max-w-7xl px-5 pt-6 sm:pt-10 pb-16">
                <nav
                    aria-label="Breadcrumb"
                    className="text-sm text-base-content/70 mb-4 flex gap-2"
                >
                    <Link to="/beers" className="link link-hover">
                        Beers
                    </Link>
                    <span aria-hidden="true">/</span>
                    <Link
                        to={`/beers?family=${encodeURIComponent(family)}`}
                        className="link link-hover"
                    >
                        {family}
                    </Link>
                    <span aria-hidden="true">/</span>
                    <span aria-current="page">{beer.name}</span>
                </nav>

                <div className="flex flex-col gap-5">
                    <BeerHeroCard
                        name={beer.name}
                        brewery={beer.brewery}
                        place={getBreweryPlace(beer.brewery)}
                        style={beer.style}
                        family={family}
                        srm={beer.srm}
                        avgRating={ratingStats.avgRating}
                        ratingCount={ratingStats.ratingCount}
                        description={full?.description}
                        postedBy={full?.postedBy}
                        postedDaysAgo={full?.postedDaysAgo}
                        updatedLabel={full?.updatedLabel}
                        wantToTry={wantToTry}
                        onToggleWantToTry={handleToggleWantToTry}
                        onCheckIn={handleCheckIn}
                        onShare={handleShare}
                    />

                    <div className="grid grid-cols-1 lg:grid-cols-[1fr_23rem] gap-5 items-start">
                        <div className="flex flex-col gap-5">
                            <VitalStatisticsCard
                                abv={beer.abv}
                                ibu={beer.ibu}
                                srm={beer.srm}
                                profile={getStyleProfile(beer.style)}
                                taste={full?.taste}
                            />
                            <TastingNotesCard
                                aroma={full?.aroma ?? []}
                                flavour={full?.flavour ?? []}
                                finish={full?.finish ?? []}
                                ingredients={full?.ingredients ?? []}
                            />
                            <CommentsCard
                                comments={comments}
                                loggedIn={loggedIn}
                                currentUserInitials={username ? initials(username) : 'YO'}
                                onAddComment={handleAddComment}
                            />
                            {full && (
                                <>
                                    <RelatedBeersCard
                                        title={`More from ${beer.brewery}`}
                                        beers={full.moreFromBrewery}
                                    />
                                    <RelatedBeersCard
                                        title="Similar beers"
                                        beers={full.similarBeers}
                                    />
                                </>
                            )}
                        </div>

                        <div className="flex flex-col gap-5">
                            <RatingsCard
                                avgRating={ratingStats.avgRating}
                                ratingCount={ratingStats.ratingCount}
                                histogram={ratingStats.histogram}
                            />
                            <ActivityCard activity={activity} />
                            {full && (
                                <AvailabilityCard
                                    type={full.availabilityType}
                                    formats={full.availabilityFormats}
                                />
                            )}
                            <WhereToFindItCard venues={full?.venues ?? []} />
                        </div>
                    </div>
                </div>
            </div>

            <CheckInModal
                ref={checkInDialogRef}
                beerName={beer.name}
                onSubmit={handleCheckInSubmit}
            />
        </div>
    );
};

export default BeerDetail;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
