import type { BeerComment } from '../../../utils/filler-beers';
import Avatar from '../Avatar';

interface CommentItemProps {
    comment: BeerComment;
    index: number;
}

const CommentItem = ({ comment, index }: CommentItemProps) => (
    <div className="flex gap-3 items-start border-t border-base-content/10 pt-4">
        <Avatar initials={comment.initials} colourIndex={index} />
        <div className="flex-1 flex flex-col gap-1 min-w-0">
            <div className="flex items-baseline gap-2 flex-wrap">
                <span className="font-bold text-sm">{comment.user}</span>
                <span className="text-xs text-base-content/70">{comment.time}</span>
            </div>
            <p className="text-sm leading-relaxed m-0">{comment.text}</p>
        </div>
    </div>
);

export default CommentItem;
