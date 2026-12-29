import { Heart, HeartSolid } from 'iconoir-react';
import { Link } from 'react-router';
import StarRating from '../../../../../components/ui/StarRating';
import type { FillerComment } from '../../../utils/filler-brewery-detail';

interface CommentItemProps {
    comment: FillerComment;
    onToggleLike: (id: string) => void;
}

const CommentItem = ({ comment, onToggleLike }: CommentItemProps) => {
    const likeCount = comment.likes + (comment.liked ? 1 : 0);

    return (
        <div className="flex gap-3 items-start border-t border-base-300 pt-3">
            <div className="avatar avatar-placeholder shrink-0 self-start">
                <div className="bg-secondary text-secondary-content w-9 rounded-full">
                    <span className="text-sm font-bold">{comment.initials}</span>
                </div>
            </div>
            <div className="flex-1 flex flex-col gap-1 min-w-0">
                <div className="flex items-baseline gap-2 flex-wrap">
                    {comment.userAccountId ? (
                        <Link
                            to={`/users/${comment.userAccountId}`}
                            className="font-bold text-sm link link-hover wrap-anywhere"
                        >
                            {comment.user}
                        </Link>
                    ) : (
                        <span className="font-bold text-sm">{comment.user}</span>
                    )}
                    <StarRating value={comment.rating} size="xs" />
                    <span className="text-xs text-base-content/70">{comment.time}</span>
                </div>
                <p className="m-0 wrap-anywhere">{comment.text}</p>
                <button
                    type="button"
                    onClick={() => onToggleLike(comment.id)}
                    className={`self-start -ml-1 inline-flex min-h-9 items-center gap-1 px-1 text-xs font-semibold ${
                        comment.liked ? 'text-primary' : 'text-base-content/70'
                    }`}
                >
                    {comment.liked ? (
                        <HeartSolid className="size-3.5" aria-hidden="true" />
                    ) : (
                        <Heart className="size-3.5" aria-hidden="true" />
                    )}
                    {likeCount} {likeCount === 1 ? 'like' : 'likes'}
                </button>
            </div>
        </div>
    );
};

export default CommentItem;
