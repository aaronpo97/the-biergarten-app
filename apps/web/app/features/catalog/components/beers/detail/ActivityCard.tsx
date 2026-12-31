import type { BeerCheckIn } from '../types';
import Avatar from '../../../../../components/ui/Avatar';
import EmptyState from '../../../../../components/ui/EmptyState';
import PanelCard from '../../../../../components/ui/PanelCard';

interface ActivityCardProps {
    activity: BeerCheckIn[];
}

const ActivityCard = ({ activity }: ActivityCardProps) => (
    <PanelCard title="Recent check-ins" aside="Mock data">
        {activity.length === 0 ? (
            <EmptyState>Nobody has checked this beer in yet.</EmptyState>
        ) : (
            <ul className="flex flex-col gap-3 list-none p-0 m-0">
                {activity.map((checkIn) => (
                    <li
                        key={checkIn.id}
                        className="grid grid-cols-[auto_minmax(0,1fr)] gap-2 text-xs"
                    >
                        <Avatar initials={checkIn.initials} />
                        <div>
                            <p className="m-0 font-semibold">
                                <span>{checkIn.user}</span> rated it{' '}
                                <span className="tabular-nums">{checkIn.rating}</span> / 5
                            </p>
                            <p className="text-base-content/70 m-0">
                                {checkIn.time} · {checkIn.format} · {checkIn.venue}
                            </p>
                            {checkIn.note && <p className="mt-1 m-0">{checkIn.note}</p>}
                        </div>
                    </li>
                ))}
            </ul>
        )}
    </PanelCard>
);

export default ActivityCard;
