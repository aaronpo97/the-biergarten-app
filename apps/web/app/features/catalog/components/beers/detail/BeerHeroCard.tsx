import type { ReactNode } from 'react';
import { Link } from 'react-router';
import { Bookmark, BookmarkSolid, CheckCircle, ShareIos } from 'iconoir-react';
import SrmSwatch from '../SrmSwatch';
import StarRating from '../../../../../components/ui/StarRating';
import LocalDate from '../../../../../components/ui/LocalDate';

interface BeerHeroCardProps {
    name: string;
    brewery: string;
    place: string;
    /** Links the brewery name when given. */
    breweryHref?: string;
    style: string;
    family?: string;
    srm: number | null;
    avgRating: number | null;
    ratingCount: number;
    description?: string;
    postedBy?: string;
    /** Links the poster's username to their profile when given. */
    postedByHref?: string;
    postedDaysAgo?: number;
    /** The API timestamp of the last edit, shown in the viewer's time zone. */
    updatedAt?: string;
    /** Extra buttons, such as the poster's edit and delete controls. */
    actions?: ReactNode;
    wantToTry: boolean;
    onToggleWantToTry: () => void;
    onCheckIn: () => void;
    onShare: () => void;
}

const BeerHeroCard = ({
    name,
    brewery,
    breweryHref,
    place,
    style,
    family,
    srm,
    avgRating,
    ratingCount,
    description,
    postedBy,
    postedByHref,
    postedDaysAgo,
    updatedAt,
    actions,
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
                    {family && <span className="badge badge-outline">{family}</span>}
                </div>
                <h1 className="font-serif text-3xl sm:text-5xl font-bold leading-tight m-0">
                    {name}
                </h1>
                <p className="text-base-content/70 m-0">
                    Brewed by{' '}
                    {breweryHref ? (
                        <Link to={breweryHref} className="font-bold link link-hover">
                            {brewery}
                        </Link>
                    ) : (
                        <span className="font-bold">{brewery}</span>
                    )}
                    {place && ` · ${place}`}
                </p>
                {ratingCount && avgRating !== null ? (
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
                        Added by{' '}
                        {postedByHref ? (
                            <Link to={postedByHref} className="font-semibold link link-hover">
                                {postedBy}
                            </Link>
                        ) : (
                            postedBy
                        )}
                        {postedDaysAgo !== undefined &&
                            (postedDaysAgo === 0
                                ? ' today'
                                : postedDaysAgo === 1
                                  ? ' yesterday'
                                  : ` ${postedDaysAgo} days ago`)}
                        {updatedAt && (
                            <>
                                {' · updated '}
                                <LocalDate value={updatedAt} />
                            </>
                        )}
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
                    {actions}
                </div>
            </div>
        </div>
    </div>
);

export default BeerHeroCard;
