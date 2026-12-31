import { useRef, useState } from 'react';
import { data, Form, Link, redirect, useNavigation } from 'react-router';
import { parseApiDate } from '../../../components/ui/LocalDate';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { showErrorToast, showSuccessToast } from '../../../components/ui/toast/toast';
import { getOptionalAuth, requireAuth, setCookieHeaders } from '../../auth/auth.server';
import {
    BeerMutationError,
    deleteBeer,
    getBeerById,
    getBeers,
    getBreweryBeers,
} from '../beers.server';
import { useActionErrorToast } from '../../auth/hooks/useActionErrorToast';
import { requireLoggedIn } from '../utils/require-logged-in';
import { getFillerDetail, getFillerStats, getStyleProfile } from '../utils/filler-beers';
import BeerHeroCard from '../components/beers/detail/BeerHeroCard';
import VitalStatisticsCard from '../components/beers/detail/VitalStatisticsCard';
import FlavourProfileCard from '../components/beers/detail/FlavourProfileCard';
import TastingNotesCard from '../components/beers/detail/TastingNotesCard';
import CommentsCard from '../components/beers/detail/CommentsCard';
import RelatedBeersCard from '../components/beers/detail/RelatedBeersCard';
import RatingsCard from '../components/beers/detail/RatingsCard';
import ActivityCard from '../components/beers/detail/ActivityCard';
import AvailabilityCard from '../components/beers/detail/AvailabilityCard';
import WhereToFindItCard from '../components/beers/detail/WhereToFindItCard';
import CheckInModal, { type CheckInPayload } from '../components/beers/detail/CheckInModal';
import type { Beer } from '../beers.server';
import type { BeerCheckIn, BeerComment, RelatedBeer } from '../components/beers/types';
import type { Route } from './+types/beer-detail';

const MORE_FROM_BREWERY_COUNT = 3;
const SIMILAR_COUNT = 3;
// "Similar beers" is filler: the API has no similarity query, so the loader picks beers of the
// same filler family from the newest beers (BEER_HANDOFF.md).
const SIMILAR_POOL_SIZE = 60;
const DAY_MS = 24 * 60 * 60 * 1000;

export const meta = ({ loaderData }: Route.MetaArgs) => [
    { title: `${loaderData?.beer.name ?? 'Beer'} | The Biergarten App` },
    {
        name: 'description',
        content: 'See tasting notes, ratings, and where to find this beer on The Biergarten App.',
    },
];

export const loader = async ({ request, params }: Route.LoaderArgs) => {
    const [{ auth, setCookie }, beer] = await Promise.all([
        getOptionalAuth(request),
        getBeerById(params.id),
    ]);

    if (!beer) {
        throw data('Beer not found.', { status: 404, statusText: 'Not Found' });
    }

    const [breweryBeers, recentBeers] = await Promise.all([
        // One extra row, because the list can include this beer.
        getBreweryBeers(beer.brewery.breweryPostId, { limit: MORE_FROM_BREWERY_COUNT + 1 }),
        getBeers({ limit: SIMILAR_POOL_SIZE }),
    ]);

    // null means the brewery was deleted after the beer loaded, so it has no other beers to show.
    const moreFromBrewery = (breweryBeers ?? [])
        .filter((b) => b.beerPostId !== beer.beerPostId)
        .slice(0, MORE_FROM_BREWERY_COUNT)
        .map(toRelatedBeer);

    const family = getFillerStats(beer.beerPostId, beer.style.styleName).family;
    const otherBreweries = recentBeers.filter(
        (b) => b.brewery.breweryPostId !== beer.brewery.breweryPostId,
    );
    const isSameFamily = (b: Beer) =>
        getFillerStats(b.beerPostId, b.style.styleName).family === family;
    const similarBeers = [
        ...otherBreweries.filter(isSameFamily),
        ...otherBreweries.filter((b) => !isSameFamily(b)),
    ]
        .slice(0, SIMILAR_COUNT)
        .map(toRelatedBeer);

    return data(
        {
            beer,
            moreFromBrewery,
            similarBeers,
            loggedIn: auth !== null,
            username: auth?.username ?? null,
            isOwner: auth !== null && auth.userAccountId === beer.postedById,
        },
        setCookieHeaders(setCookie),
    );
};

export const action = async ({ request, params }: Route.ActionArgs) => {
    const { auth, setCookie } = await requireAuth(request);
    const form = await request.formData();

    if (form.get('intent') !== 'delete') {
        throw data('Unknown beer action.', { status: 400, statusText: 'Bad Request' });
    }

    try {
        await deleteBeer(params.id, auth.accessToken);
    } catch (err) {
        if (err instanceof BeerMutationError) {
            return data({ error: err.message }, setCookieHeaders(setCookie));
        }
        throw err;
    }

    return redirect('/beers?deleted=1', setCookieHeaders(setCookie));
};

const toRelatedBeer = (beer: Beer): RelatedBeer => ({
    id: beer.beerPostId,
    name: beer.name,
    style: beer.style.styleName,
    abv: beer.abv,
    srm: getFillerStats(beer.beerPostId, beer.style.styleName).srm,
});

const initials = (username: string) => username.slice(0, 2).toUpperCase();

const daysSince = (iso: string) =>
    Math.max(0, Math.floor((Date.now() - parseApiDate(iso).getTime()) / DAY_MS));

const BeerDetail = ({ loaderData, actionData }: Route.ComponentProps) => {
    const { beer, moreFromBrewery, similarBeers, loggedIn, username, isOwner } = loaderData;
    const stats = getFillerStats(beer.beerPostId, beer.style.styleName);
    const filler = getFillerDetail(beer.beerPostId);
    const navigation = useNavigation();
    const isDeleting =
        navigation.state !== 'idle' && navigation.formData?.get('intent') === 'delete';

    // Want-to-try, check-ins, ratings and comments have no backend yet (BEER_HANDOFF.md), so
    // they start from filler and live in local state.
    const [wantToTry, setWantToTry] = useState(false);
    const [comments, setComments] = useState<BeerComment[]>(filler.comments);
    const [activity, setActivity] = useState<BeerCheckIn[]>(filler.activity);
    const [ratingStats, setRatingStats] = useState({
        avgRating: stats.avgRating,
        ratingCount: stats.ratingCount,
        histogram: stats.ratingHistogram,
    });
    const checkInDialogRef = useRef<HTMLDialogElement>(null);
    const deleteDialogRef = useRef<HTMLDialogElement>(null);

    useActionErrorToast(actionData?.error);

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
            const histogram = prev.histogram.map((count, i) =>
                i === starIndex ? count + 1 : count,
            ) as typeof prev.histogram;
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

    const place = [beer.brewery.cityName, beer.brewery.countryName].filter(Boolean).join(', ');

    const ownerActions = isOwner ? (
        <>
            <Link
                to={`/beers/${beer.beerPostId}/edit`}
                className="btn btn-sm control-compact btn-outline btn-primary"
            >
                Edit
            </Link>
            <button
                type="button"
                onClick={() => deleteDialogRef.current?.showModal()}
                className="btn btn-sm control-compact btn-outline btn-error"
            >
                Delete
            </button>
        </>
    ) : undefined;

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="px-[clamp(1rem,2.6vw,1.25rem)] pt-[clamp(1.25rem,4vw,2rem)] pb-[clamp(2.5rem,8vw,4rem)] tablet:max-lg:px-8">
                <div className="mx-auto flex max-w-308 flex-col gap-4">
                    <nav
                        aria-label="Breadcrumb"
                        className="flex flex-wrap gap-2 text-sm text-base-content/70"
                    >
                        <Link to="/beers" className="link link-primary font-medium">
                            Beers
                        </Link>
                        <span aria-hidden="true">/</span>
                        <Link
                            to={`/beers?family=${encodeURIComponent(stats.family)}`}
                            className="link link-hover"
                        >
                            {stats.family}
                        </Link>
                        <span aria-hidden="true">/</span>
                        <span aria-current="page" className="min-w-0 wrap-anywhere">
                            {beer.name}
                        </span>
                    </nav>

                    <BeerHeroCard
                        name={beer.name}
                        brewery={beer.brewery.breweryName}
                        breweryHref={`/breweries/${beer.brewery.breweryPostId}`}
                        place={place}
                        style={beer.style.styleName}
                        family={stats.family}
                        srm={stats.srm}
                        avgRating={ratingStats.ratingCount ? ratingStats.avgRating : null}
                        ratingCount={ratingStats.ratingCount}
                        description={beer.description}
                        postedBy={beer.postedByUsername}
                        postedByHref={`/users/${beer.postedById}`}
                        postedDaysAgo={daysSince(beer.createdAt)}
                        updatedAt={beer.updatedAt ?? undefined}
                        actions={ownerActions}
                        wantToTry={wantToTry}
                        onToggleWantToTry={handleToggleWantToTry}
                        onCheckIn={handleCheckIn}
                        onShare={handleShare}
                    />

                    {/* Two columns when both fit, such as at 834px; from 900px they take a 2:1 split. */}
                    <div className="flex flex-wrap items-start gap-3">
                        <div className="flex min-w-0 grow-[999] basis-[min(100%,30rem)] flex-col gap-3 tablet:basis-100 aside:grow-[10] aside:basis-0 aside:self-stretch">
                            <VitalStatisticsCard
                                abv={beer.abv}
                                ibu={beer.ibu}
                                srm={stats.srm}
                                profile={getStyleProfile(beer.style.styleName)}
                            />
                            <div className="rounded-box aside:shadow aside:sticky aside:top-20 aside:max-h-[calc(100vh-6rem)] aside:overflow-auto">
                                <CommentsCard
                                    comments={comments}
                                    loggedIn={loggedIn}
                                    currentUserInitials={username ? initials(username) : 'YO'}
                                    onAddComment={handleAddComment}
                                />
                            </div>
                        </div>

                        <div className="flex min-w-0 grow basis-75 flex-col gap-3 aside:grow-[5] aside:basis-0">
                            <FlavourProfileCard taste={filler.taste} />
                            <TastingNotesCard
                                aroma={filler.aroma}
                                flavour={filler.flavour}
                                finish={filler.finish}
                                ingredients={filler.ingredients}
                            />
                            <RatingsCard
                                avgRating={ratingStats.avgRating}
                                ratingCount={ratingStats.ratingCount}
                                histogram={ratingStats.histogram}
                            />
                            <ActivityCard activity={activity} />
                            <AvailabilityCard
                                type={filler.availabilityType}
                                formats={filler.availabilityFormats}
                            />
                            <WhereToFindItCard venues={filler.venues} />
                            {(moreFromBrewery.length > 0 || similarBeers.length > 0) && (
                                <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,20rem),1fr))] gap-5">
                                    {moreFromBrewery.length > 0 && (
                                        <RelatedBeersCard
                                            title={`More from ${beer.brewery.breweryName}`}
                                            beers={moreFromBrewery}
                                        />
                                    )}
                                    {similarBeers.length > 0 && (
                                        <RelatedBeersCard
                                            title="Similar beers"
                                            beers={similarBeers}
                                        />
                                    )}
                                </div>
                            )}
                        </div>
                    </div>
                </div>
            </div>

            <CheckInModal
                ref={checkInDialogRef}
                beerName={beer.name}
                onSubmit={handleCheckInSubmit}
            />

            {isOwner && (
                <dialog ref={deleteDialogRef} className="modal" aria-labelledby="delete-beer-title">
                    <div className="modal-box">
                        <h2 id="delete-beer-title" className="font-serif text-2xl font-bold m-0">
                            Delete {beer.name}?
                        </h2>
                        <p className="text-base-content/70">
                            This removes the beer and its comments for everyone. You cannot undo
                            this.
                        </p>
                        <div className="modal-action">
                            <form method="dialog">
                                <button type="submit" className="btn">
                                    Cancel
                                </button>
                            </form>
                            <Form method="post">
                                <input type="hidden" name="intent" value="delete" />
                                <button
                                    type="submit"
                                    className="btn btn-error"
                                    disabled={isDeleting}
                                >
                                    {isDeleting && (
                                        <span className="loading loading-spinner loading-sm" />
                                    )}
                                    Delete beer
                                </button>
                            </Form>
                        </div>
                    </div>
                    <form method="dialog" className="modal-backdrop">
                        <button type="submit">Close</button>
                    </form>
                </dialog>
            )}
        </div>
    );
};

export default BeerDetail;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
