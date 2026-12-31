import { useState } from 'react';
import Avatar from './Avatar';

interface CommentComposerProps {
    initials: string;
    placeholder: string;
    avatarClassName?: string;
    onSubmit: (text: string) => void;
}

const CommentComposer = ({
    initials,
    placeholder,
    avatarClassName,
    onSubmit,
}: CommentComposerProps) => {
    const [commentText, setCommentText] = useState('');

    const handleSubmit = () => {
        const text = commentText.trim();
        if (!text) return;
        onSubmit(text);
        setCommentText('');
    };

    return (
        <div className="flex gap-3 items-start">
            <Avatar initials={initials} className={avatarClassName} />
            <div className="flex-1 flex flex-col gap-2">
                <textarea
                    rows={3}
                    placeholder={placeholder}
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
    );
};

export default CommentComposer;
