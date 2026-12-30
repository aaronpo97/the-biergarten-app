import { Link } from 'react-router';

interface ProfileStat {
    label: string;
    value: number;
}

interface ProfileSidebarCardProps {
    displayName: string;
    username: string;
    bio: string;
    /** Omitted for a profile with no location, which drops the row rather than showing a blank one. */
    location?: string;
    joinedLabel: string;
    stats: ProfileStat[];
    isOwnProfile: boolean;
    isFollowing: boolean;
    onToggleFollow: () => void;
}

const ACTION_CLASS = 'btn btn-primary btn-block [--size:2.25rem] pointer-coarse:[--size:2.5rem]';

const ProfileSidebarCard = ({
    displayName,
    username,
    bio,
    location,
    joinedLabel,
    stats,
    isOwnProfile,
    isFollowing,
    onToggleFollow,
}: ProfileSidebarCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-3 p-4">
            <h1 className="m-0 text-4xl leading-[1.04] font-extrabold tracking-[-0.015em]">
                {displayName}
            </h1>
            <p className="m-0 text-sm break-words text-base-content/70">@{username}</p>
            {bio && <p className="m-0 text-base break-words">{bio}</p>}
            {location && <p className="m-0 text-sm text-base-content/70">{location}</p>}
            <p className="m-0 text-sm text-base-content/70">{joinedLabel}</p>

            {isOwnProfile ? (
                <Link to="/account" className={`${ACTION_CLASS} btn-outline`}>
                    Edit profile
                </Link>
            ) : (
                <button
                    type="button"
                    onClick={onToggleFollow}
                    className={`${ACTION_CLASS} ${isFollowing ? 'btn-outline' : ''}`}
                >
                    {isFollowing ? 'Following' : 'Follow'}
                </button>
            )}

            <dl className="m-0 mt-1 divide-y divide-base-300 border-t border-base-300 text-sm">
                {stats.map((stat) => (
                    <div
                        key={stat.label}
                        className="flex flex-wrap items-center justify-between gap-2 py-2 last:pb-0"
                    >
                        <dt className="text-base-content/70">{stat.label}</dt>
                        <dd className="m-0 font-semibold tabular-nums">{stat.value}</dd>
                    </div>
                ))}
            </dl>
        </div>
    </div>
);

export default ProfileSidebarCard;
