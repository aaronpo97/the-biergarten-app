import { Heart, HeartSolid } from 'iconoir-react';
import { formatBreweryAddress } from '../../utils/format-address';
import type { Brewery } from '../../breweries.server';

interface BreweryHeaderCardProps {
    brewery: Brewery;
    liked: boolean;
    likeCount: number;
    onToggleLike: () => void;
}

const BreweryHeaderCard = ({ brewery, liked, likeCount, onToggleLike }: BreweryHeaderCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-3 p-6">
            {brewery.foundedYear !== null && (
                <div className="flex flex-wrap">
                    <span className="badge border-base-300 bg-base-300 text-xs">
                        Est. {brewery.foundedYear}
                    </span>
                </div>
            )}
            <h1 className="font-serif text-page m-0">{brewery.breweryName}</h1>
            {brewery.location && (
                <p className="text-base text-base-content/70 wrap-anywhere m-0">
                    {formatBreweryAddress(brewery.location)}
                </p>
            )}
            <p className="text-lg text-pretty whitespace-pre-line wrap-anywhere m-0">
                {brewery.description}
            </p>
            <div className="mt-2 flex">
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
            </div>
        </div>
    </div>
);

export default BreweryHeaderCard;
