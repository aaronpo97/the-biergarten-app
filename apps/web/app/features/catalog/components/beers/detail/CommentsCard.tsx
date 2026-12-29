import { useState } from 'react';
import type { BeerComment } from '../types';
import Avatar from '../Avatar';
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
    const [commentText, setCommentText] = useState('');

    const handleSubmit = () => {
        const text = commentText.trim();
        if (!text) return;
        onAddComment(text);
        setCommentText('');
    };

    return (
        <PanelCard title="Comments" aside={comments.length}>
            {loggedIn ? (
                <div className="flex gap-3 items-start">
                    <Avatar initials={currentUserInitials} />
                    <div className="flex-1 flex flex-col gap-2">
                        <textarea
                            rows={3}
                            placeholder="What did you notice in the glass?"
                            value={commentText}
                            onChange={(e) => setCommentText(e.target.value)}
                            className="textarea w-full text-base sm:text-sm"
                        />
                        <button
                            type="button"
                            onClick={handleSubmit}
                            disabled={!commentText.trim()}
                            className="btn btn-sm btn-primary self-end"
                        >
                            Post comment
                        </button>
                    </div>
                </div>
            ) : (
                <div role="alert" className="alert alert-info alert-soft">
                    Sign in to comment on beers.
                </div>
            )}

            {comments.length > 0 ? (
                <div className="flex flex-col gap-4">
                    {comments.map((comment, i) => (
                        <CommentItem key={comment.id} comment={comment} index={i} />
                    ))}
                </div>
            ) : (
                <EmptyState>No comments yet. Start the conversation.</EmptyState>
            )}
        </PanelCard>
    );
};

export default CommentsCard;
