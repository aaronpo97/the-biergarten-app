import CommentComposer from '../../../../../components/ui/CommentComposer';
import SidebarCard from '../../shared/SidebarCard';
import CommentItem from './CommentItem';
import type { FillerComment } from '../../../utils/filler-brewery-detail';

interface CommentsCardProps {
    comments: FillerComment[];
    loggedIn: boolean;
    currentUserInitials: string;
    onAddComment: (text: string) => void;
    onToggleCommentLike: (id: string) => void;
}

const CommentsCard = ({
    comments,
    loggedIn,
    currentUserInitials,
    onAddComment,
    onToggleCommentLike,
}: CommentsCardProps) => {
    return (
        <SidebarCard
            title="Comments"
            aside={<span className="text-sm text-base-content/70">{comments.length}</span>}
        >
            {loggedIn ? (
                <CommentComposer
                    initials={currentUserInitials}
                    placeholder="Share your thoughts on this brewery"
                    avatarClassName="self-start"
                    onSubmit={onAddComment}
                />
            ) : (
                <div role="alert" className="alert alert-info alert-soft">
                    Sign in to like, rate, and comment on breweries.
                </div>
            )}

            {comments.length > 0 ? (
                <div className="flex flex-col gap-3">
                    {comments.map((comment) => (
                        <CommentItem
                            key={comment.id}
                            comment={comment}
                            onToggleLike={onToggleCommentLike}
                        />
                    ))}
                </div>
            ) : (
                <div className="border border-dashed border-base-content/20 rounded-field p-5 text-center text-base-content/70">
                    No comments yet. Start the conversation.
                </div>
            )}
        </SidebarCard>
    );
};

export default CommentsCard;
