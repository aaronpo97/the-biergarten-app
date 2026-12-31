import { Bookmark, BookmarkSolid } from 'iconoir-react';
import type { ReactNode } from 'react';
import { Link } from 'react-router';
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
        {/* Phones use a grid, so the swatch sits beside the badges and the rest spans both columns. */}
        <div className="card-body flex-row flex-wrap content-start gap-x-7 gap-y-3 p-4 max-tablet:grid max-tablet:grid-cols-[4.5rem_minmax(0,1fr)] max-tablet:items-center max-tablet:gap-x-3 max-tablet:gap-y-2">
            <div className="size-55 max-w-full shrink-0 max-tablet:size-18">
                <SrmSwatch srm={srm} size="lg" className="rounded-lg! [&>svg]:hidden" />
            </div>
            <div className="flex min-w-0 grow-[999] basis-[min(100%,28rem)] flex-col gap-2 max-tablet:contents max-tablet:[&>*]:col-span-2 max-tablet:[&>*:first-child]:col-span-1">
                <div className="flex items-center gap-2 flex-wrap">
                    <span className="badge border-base-300 bg-base-300">{style}</span>
                    {family && <span className="badge border-base-300 bg-base-300">{family}</span>}
                </div>
                <h1 className="font-serif text-page mx-0 mt-4 mb-1 max-tablet:mt-1 max-tablet:mb-0">
                    {name}
                </h1>
                <p className="text-sm text-base-content/70 m-0">
                    Brewed by{' '}
                    {breweryHref ? (
                        <Link to={breweryHref} className="font-medium link link-primary">
                            {brewery}
                        </Link>
                    ) : (
                        <span className="font-medium">{brewery}</span>
                    )}
                    {place && ` · ${place}`}
                </p>
                {ratingCount && avgRating !== null ? (
                    <div className="flex flex-wrap items-center gap-x-2">
                        <StarRating value={avgRating} size="sm" />
                        <span className="text-sm font-bold">{avgRating.toFixed(1)}</span>
                        <span className="text-sm text-base-content/70">
                            ({ratingCount} ratings)
                        </span>
                    </div>
                ) : (
                    <span className="text-sm text-base-content/70">Not yet rated</span>
                )}
                {description && <p className="text-pretty m-0 max-w-160">{description}</p>}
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
                <div className="flex flex-wrap gap-2 max-tablet:justify-center">
                    <button
                        type="button"
                        onClick={onCheckIn}
                        className="btn btn-sm btn-primary min-h-9"
                    >
                        Check in
                    </button>
                    <button
                        type="button"
                        onClick={onToggleWantToTry}
                        aria-pressed={wantToTry}
                        className={`btn btn-sm control-compact btn-primary ${wantToTry ? '' : 'btn-outline'}`}
                    >
                        {wantToTry ? (
                            <BookmarkSolid className="size-4" aria-hidden="true" />
                        ) : (
                            <Bookmark className="size-4" aria-hidden="true" />
                        )}
                        {wantToTry ? 'Saved to want-to-try' : 'Want to try'}
                    </button>
                    <button
                        type="button"
                        onClick={onShare}
                        className="btn btn-sm control-compact border-base-300 bg-base-300"
                    >
                        Share
                    </button>
                    {actions}
                </div>
            </div>
        </div>
    </div>
);

export default BeerHeroCard;
