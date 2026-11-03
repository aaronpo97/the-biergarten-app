import SidebarCard from '../shared/SidebarCard';
import KeyValueRow from '../shared/KeyValueRow';

interface CommunityStatsCardProps {
    likeCount: number;
    ratingsCount: number;
    commentCount: number;
}

const CommunityStatsCard = ({ likeCount, ratingsCount, commentCount }: CommunityStatsCardProps) => (
    <SidebarCard title="Community">
        <KeyValueRow label="Likes" value={likeCount} />
        <KeyValueRow label="Ratings" value={ratingsCount} />
        <KeyValueRow label="Comments" value={commentCount} />
    </SidebarCard>
);

export default CommunityStatsCard;
