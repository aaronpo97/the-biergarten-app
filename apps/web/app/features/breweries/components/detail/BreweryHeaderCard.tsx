import { Heart, HeartSolid } from 'iconoir-react';
import StarRating from '../../../../components/ui/StarRating';
import { formatBreweryAddress } from '../../utils/format-address';
import type { Brewery } from '../../breweries.server';

interface BreweryHeaderCardProps {
    brewery: Brewery;
    foundedYear: number;
    liked: boolean;
    likeCount: number;
    avgRating: number;
    ratingsCount: number;
    onToggleLike: () => void;
}

const BreweryHeaderCard = ({
    brewery,
    foundedYear,
    liked,
    likeCount,
    avgRating,
    ratingsCount,
    onToggleLike,
}: BreweryHeaderCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-3 p-4">
            <div className="flex flex-wrap">
                <span className="badge border-base-300 bg-base-300 text-xs">
                    Est. {foundedYear}
                </span>
            </div>
            <h1 className="font-serif text-page m-0 mt-3">{brewery.breweryName}</h1>
            {brewery.location && (
                <p className="text-sm text-base-content/70 wrap-anywhere m-0">
                    {formatBreweryAddress(brewery.location)}
                </p>
            )}
            <div className="flex items-center gap-3 flex-wrap">
                <button
                    type="button"
                    onClick={onToggleLike}
                    className={`btn btn-sm ${liked ? 'btn-primary' : 'btn-outline btn-primary'}`}
                >
                    {liked ? (
                        <HeartSolid className="size-4" aria-hidden="true" />
                    ) : (
                        <Heart className="size-4" aria-hidden="true" />
                    )}
                    {liked ? 'Liked' : 'Like'} · {likeCount}
                </button>
                <div className="flex flex-wrap items-center gap-2 text-sm whitespace-nowrap">
                    <StarRating value={avgRating} size="sm" />
                    <span className="font-bold">{avgRating.toFixed(1)}</span>
                    <span className="text-base-content/70">
                        ({ratingsCount} {ratingsCount === 1 ? 'rating' : 'ratings'})
                    </span>
                </div>
            </div>
            <p className="text-pretty whitespace-pre-line wrap-anywhere m-0">
                {brewery.description}
            </p>
        </div>
    </div>
);

export default BreweryHeaderCard;
