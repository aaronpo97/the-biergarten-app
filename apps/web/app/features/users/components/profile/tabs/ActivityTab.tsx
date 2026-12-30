import EmptyState from '../../../../../components/ui/EmptyState';
import StarRating from '../../../../../components/ui/StarRating';
import type { FillerActivity } from '../../../utils/filler-user-profile';

interface ActivityTabProps {
    activity: FillerActivity[];
}

const ActivityTab = ({ activity }: ActivityTabProps) => {
    if (activity.length === 0) {
        return (
            <EmptyState>
                No activity yet. Ratings, likes, and comments will show up here.
            </EmptyState>
        );
    }

    return (
        <div className="flex flex-col gap-3">
            {activity.map((item) => (
                <div key={item.id} className="card bg-base-100 shadow">
                    <div className="card-body flex-row items-start gap-3 p-4">
                        <div
                            aria-hidden="true"
                            className="size-9 shrink-0 rounded-lg bg-(--color-highlight)"
                        />
                        <div className="flex min-w-0 flex-1 flex-col gap-1 break-words">
                            <p className="m-0 text-sm font-semibold">
                                {item.verb} {item.target}
                            </p>
                            {item.rating !== undefined && (
                                <StarRating value={item.rating} size="xs" />
                            )}
                            {item.comment && <p className="m-0 text-base">{item.comment}</p>}
                            <p className="m-0 text-xs text-base-content/70">{item.time}</p>
                        </div>
                    </div>
                </div>
            ))}
        </div>
    );
};

export default ActivityTab;
