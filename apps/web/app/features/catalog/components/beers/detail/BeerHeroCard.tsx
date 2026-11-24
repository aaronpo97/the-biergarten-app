import { Bookmark, BookmarkSolid, CheckCircle, ShareIos } from 'iconoir-react';
import SrmSwatch from '../SrmSwatch';
import StarRating from '../../../../../components/ui/StarRating';

interface BeerHeroCardProps {
    name: string;
    brewery: string;
    place: string;
    style: string;
    family: string;
    srm: number;
    avgRating: number;
    ratingCount: number;
    description?: string;
    postedBy?: string;
    postedDaysAgo?: number;
    updatedLabel?: string;
    wantToTry: boolean;
    onToggleWantToTry: () => void;
    onCheckIn: () => void;
    onShare: () => void;
}

const BeerHeroCard = ({
    name,
    brewery,
    place,
    style,
    family,
    srm,
    avgRating,
    ratingCount,
    description,
    postedBy,
    postedDaysAgo,
    updatedLabel,
    wantToTry,
    onToggleWantToTry,
    onCheckIn,
    onShare,
}: BeerHeroCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-5 sm:flex-row">
            <SrmSwatch srm={srm} size="lg" className="sm:w-64 sm:h-64" />
            <div className="flex flex-col gap-3 min-w-0">
                <div className="flex items-center gap-2 flex-wrap">
                    <span className="badge bg-[var(--color-highlight)] text-[var(--color-highlight-content)]">
                        {style}
                    </span>
                    <span className="badge badge-outline">{family}</span>
                </div>
                <h1 className="font-serif text-3xl sm:text-5xl font-bold leading-tight m-0">
                    {name}
                </h1>
                <p className="text-base-content/70 m-0">
                    Brewed by <span className="font-bold">{brewery}</span>
                    {place && ` · ${place}`}
                </p>
                {ratingCount ? (
                    <div className="flex flex-wrap items-center gap-x-1.5">
                        <StarRating value={avgRating} size="sm" />
                        <span className="font-bold">{avgRating.toFixed(1)}</span>
                        <span className="text-sm text-base-content/70">
                            ({ratingCount} ratings)
                        </span>
                    </div>
                ) : (
                    <span className="text-sm text-base-content/70">Not yet rated</span>
                )}
                {description && (
                    <p className="text-base-content/70 leading-relaxed text-pretty m-0 max-w-prose">
                        {description}
                    </p>
                )}
                {postedBy && (
                    <p className="text-sm text-base-content/70 m-0">
                        Added by {postedBy} {postedDaysAgo} days ago · updated {updatedLabel}
                    </p>
                )}
                <div className="flex flex-wrap gap-2 mt-auto pt-2">
                    <button type="button" onClick={onCheckIn} className="btn btn-primary">
                        <CheckCircle className="size-4" aria-hidden="true" />
                        Check in
                    </button>
                    <button
                        type="button"
                        onClick={onToggleWantToTry}
                        aria-pressed={wantToTry}
                        className={`btn ${wantToTry ? 'btn-neutral' : 'btn-outline'}`}
                    >
                        {wantToTry ? (
                            <BookmarkSolid className="size-4" aria-hidden="true" />
                        ) : (
                            <Bookmark className="size-4" aria-hidden="true" />
                        )}
                        {wantToTry ? 'Saved to want-to-try' : 'Want to try'}
                    </button>
                    <button type="button" onClick={onShare} className="btn btn-outline">
                        <ShareIos className="size-4" aria-hidden="true" />
                        Share
                    </button>
                </div>
            </div>
        </div>
    </div>
);

export default BeerHeroCard;
