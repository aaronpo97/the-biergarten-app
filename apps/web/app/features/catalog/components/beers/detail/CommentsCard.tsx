import CommentComposer from '../../../../../components/ui/CommentComposer';
import type { BeerComment } from '../types';
import EmptyState from '../../../../../components/ui/EmptyState';
import PanelCard from '../../../../../components/ui/PanelCard';
import CommentItem from './CommentItem';

interface CommentsCardProps {
    comments: BeerComment[];
    loggedIn: boolean;
    currentUserInitials: string;
    onAddComment: (text: string) => void;
}

const CommentsCard = ({
    comments,
    loggedIn,
    currentUserInitials,
    onAddComment,
}: CommentsCardProps) => {
    return (
        <PanelCard title="Comments" aside={comments.length}>
            {loggedIn ? (
                <CommentComposer
                    initials={currentUserInitials}
                    placeholder="What did you notice in the glass?"
                    onSubmit={onAddComment}
                />
            ) : (
                <div role="alert" className="alert alert-info alert-soft p-3">
                    Sign in to comment on beers.
                </div>
            )}

            {comments.length > 0 ? (
                <div className="flex flex-col gap-3">
                    {comments.map((comment) => (
                        <CommentItem key={comment.id} comment={comment} />
                    ))}
                </div>
            ) : (
                <EmptyState>No comments yet. Start the conversation.</EmptyState>
            )}
        </PanelCard>
    );
};

export default CommentsCard;
