import type { BeerComment } from '../types';
import Avatar from '../../../../../components/ui/Avatar';

interface CommentItemProps {
    comment: BeerComment;
}

const CommentItem = ({ comment }: CommentItemProps) => (
    <div className="flex gap-3 items-start border-t border-base-300 pt-3">
        <Avatar initials={comment.initials} />
        <div className="flex-1 flex flex-col gap-1 min-w-0">
            <div className="flex items-center gap-2 flex-wrap">
                <span className="font-bold text-sm">{comment.user}</span>
                <span className="text-xs text-base-content/70">{comment.time}</span>
            </div>
            <p className="m-0">{comment.text}</p>
        </div>
    </div>
);

export default CommentItem;
