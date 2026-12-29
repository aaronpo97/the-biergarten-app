import { useState } from 'react';
import { NavArrowLeft } from 'iconoir-react';
import { data, Link, useFetcher } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { getOptionalAuth, requireAuth, setCookieHeaders } from '../../auth/auth.server';
import { getBreweryById, setBreweryRating } from '../breweries.server';
import { getBreweryBeers } from '../../catalog/beers.server';
import { getFillerStats } from '../../catalog/utils/filler-beers';
import BreweryHeaderCard from '../components/detail/BreweryHeaderCard';
import YourRatingCard from '../components/detail/YourRatingCard';
import BeerListCard from '../components/detail/BeerListCard';
import CommentsCard from '../components/detail/comments/CommentsCard';
import LocationCard from '../components/detail/LocationCard';
import BreweryDetailsCard from '../components/detail/BreweryDetailsCard';
import BeerStyleBreakdownCard from '../components/detail/BeerStyleBreakdownCard';
import CommunityStatsCard from '../components/detail/CommunityStatsCard';
import {
    FILLER_BREWERY_META,
    FILLER_COMMENTS,
    type FillerBeer,
} from '../utils/filler-brewery-detail';
import type { Route } from './+types/brewery-detail';

export const meta = ({}: Route.MetaArgs) => [
    { title: 'Brewery | The Biergarten App' },
    {
        name: 'description',
        content: "See a brewery's beers, location, and community ratings on The Biergarten App.",
    },
];

export const loader = async ({ request, params }: Route.LoaderArgs) => {
    const { auth, setCookie } = await getOptionalAuth(request);
    const [brewery, breweryBeers] = await Promise.all([
        getBreweryById(params.id, auth?.accessToken),
        getBreweryBeers(params.id),
    ]);

    if (!brewery || !breweryBeers) {
        throw data('Brewery not found.', { status: 404, statusText: 'Not Found' });
    }

    // Beer ratings have no backend yet, so each beer shows a filler rating (BEER_HANDOFF.md).
    const beers: FillerBeer[] = breweryBeers.map((beer) => ({
        id: beer.beerPostId,
        name: beer.name,
        description: beer.description,
        style: beer.style.styleName,
        abv: beer.abv,
        rating: getFillerStats(beer.beerPostId, beer.style.styleName).avgRating,
    }));

    return data(
        {
            brewery,
            beers,
            loggedIn: auth !== null,
            username: auth?.username ?? null,
            userAccountId: auth?.userAccountId ?? null,
        },
        setCookieHeaders(setCookie),
    );
};

export const action = async ({ request }: Route.ActionArgs) => {
    const { auth, setCookie } = await requireAuth(request);
    const form = await request.formData();
    const intent = form.get('intent');
    const breweryPostId = form.get('breweryPostId');
    const rating = form.get('rating');

    const ratingValue = typeof rating === 'string' ? Number(rating) : NaN;

    if (
        intent !== 'rate' ||
        typeof breweryPostId !== 'string' ||
        !Number.isInteger(ratingValue) ||
        ratingValue < 1 ||
        ratingValue > 5
    ) {
        throw data('Invalid rating request.', { status: 400, statusText: 'Bad Request' });
    }

    await setBreweryRating(breweryPostId, ratingValue, auth.accessToken);
    return data(null, setCookieHeaders(setCookie));
};

const initials = (username: string) => username.slice(0, 2).toUpperCase();

const BreweryDetail = ({ loaderData }: Route.ComponentProps) => {
    const { brewery, beers, loggedIn, username, userAccountId } = loaderData;

    const [liked, setLiked] = useState(false);
    const [likeCount, setLikeCount] = useState(FILLER_BREWERY_META.likeCount);
    const [comments, setComments] = useState(FILLER_COMMENTS);
    const ratingFetcher = useFetcher();

    const pendingRating = ratingFetcher.formData?.get('rating');
    const yourRating = pendingRating ? Number(pendingRating) : (brewery.yourRating ?? 0);

    const handleToggleLike = () => {
        setLiked((prev) => !prev);
        setLikeCount((prev) => prev + (liked ? -1 : 1));
    };

    const handleRatingChange = (next: number) => {
        ratingFetcher.submit(
            { intent: 'rate', breweryPostId: brewery.breweryPostId, rating: String(next) },
            { method: 'post' },
        );
    };

    const handleAddComment = (text: string) => {
        setComments((prev) => [
            {
                id: crypto.randomUUID(),
                user: username ?? 'you',
                userAccountId: userAccountId ?? undefined,
                initials: username ? initials(username) : 'YO',
                rating: yourRating,
                time: 'just now',
                text,
                likes: 0,
                liked: false,
            },
            ...prev,
        ]);
    };

    const handleToggleCommentLike = (id: string) => {
        setComments((prev) =>
            prev.map((comment) =>
                comment.id === id ? { ...comment, liked: !comment.liked } : comment,
            ),
        );
    };

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="px-[clamp(1rem,2.6vw,1.25rem)] pt-[clamp(1.25rem,4vw,2rem)] pb-[clamp(2.5rem,8vw,4rem)] tablet:max-lg:px-8">
                <div className="mx-auto flex max-w-[77rem] flex-col gap-6">
                    <Link
                        to="/breweries"
                        className="btn btn-sm gap-1.5 self-start border-base-300 bg-base-300 pl-2"
                    >
                        <NavArrowLeft className="size-4" aria-hidden="true" />
                        Back to breweries
                    </Link>

                    <div className="flex flex-wrap items-start gap-4">
                        <div className="flex min-w-0 flex-[999_1_min(100%,30rem)] flex-col gap-3">
                            <BreweryHeaderCard
                                brewery={brewery}
                                foundedYear={FILLER_BREWERY_META.foundedYear}
                                liked={liked}
                                likeCount={likeCount}
                                avgRating={brewery.averageRating ?? 0}
                                ratingsCount={brewery.ratingCount}
                                onToggleLike={handleToggleLike}
                            />
                            <YourRatingCard value={yourRating} onChange={handleRatingChange} />
                            <BeerListCard
                                beers={beers}
                                addBeerHref={
                                    loggedIn
                                        ? `/beers/new?breweryId=${brewery.breweryPostId}`
                                        : undefined
                                }
                            />
                            <CommentsCard
                                comments={comments}
                                loggedIn={loggedIn}
                                currentUserInitials={username ? initials(username) : 'YO'}
                                onAddComment={handleAddComment}
                                onToggleCommentLike={handleToggleCommentLike}
                            />
                        </div>

                        {/* The container query pairs the cards only where this column has wrapped
                            below the main one and has room for two. */}
                        <div className="@container min-w-0 flex-[1_1_20rem]">
                            <div className="flex flex-col gap-3 tablet:@paired:grid tablet:@paired:grid-cols-2 tablet:@paired:items-start">
                                {brewery.location && (
                                    <div className="min-w-0 tablet:@paired:row-span-2">
                                        <LocationCard
                                            breweryName={brewery.breweryName}
                                            location={brewery.location}
                                            website={FILLER_BREWERY_META.website}
                                        />
                                    </div>
                                )}
                                <BreweryDetailsCard
                                    foundedYear={FILLER_BREWERY_META.foundedYear}
                                    type={FILLER_BREWERY_META.type}
                                    beerCount={beers.length}
                                />
                                {beers.length > 0 && (
                                    <div className="min-w-0 tablet:@paired:order-last tablet:@paired:col-span-2">
                                        <BeerStyleBreakdownCard
                                            beers={beers}
                                            className="tablet:@paired:grid tablet:@paired:grid-cols-3 tablet:@paired:gap-x-4 tablet:@paired:[&>h2]:col-span-3"
                                        />
                                    </div>
                                )}
                                <CommunityStatsCard
                                    likeCount={likeCount}
                                    ratingsCount={brewery.ratingCount}
                                    commentCount={comments.length}
                                />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default BreweryDetail;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
