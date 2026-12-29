import type { BeerCheckIn } from '../types';
import Avatar from '../Avatar';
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
            <ul className="flex flex-col gap-3.5 list-none p-0 m-0">
                {activity.map((checkIn, i) => (
                    <li key={checkIn.id} className="grid grid-cols-[40px_1fr] gap-3">
                        <Avatar initials={checkIn.initials} colourIndex={i} />
                        <div>
                            <p className="m-0">
                                <span className="font-bold">{checkIn.user}</span> rated it{' '}
                                <span className="tabular-nums font-medium">{checkIn.rating}</span> /
                                5
                            </p>
                            <p className="text-sm text-base-content/70 m-0">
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
