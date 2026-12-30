import { Link } from 'react-router';

interface SessionInfoCardProps {
    username: string;
    userAccountId: string;
}

const SessionInfoCard = ({ username, userAccountId }: SessionInfoCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-3 p-4">
            <h1 className="font-serif text-form wrap-anywhere">Welcome, {username}!</h1>
            <p className="text-base text-base-content/70">
                You are successfully authenticated. This is a protected page that requires a valid
                session.
            </p>

            <div className="flex flex-col gap-3 rounded-xl bg-base-200 p-4">
                <p className="text-sm font-bold">Session Info</p>
                <dl className="flex flex-col gap-3">
                    <div>
                        <dt className="text-sm text-base-content/70">Username</dt>
                        <dd className="font-mono text-lg font-bold wrap-anywhere">{username}</dd>
                    </div>
                    <div>
                        <dt className="text-sm text-base-content/70">User ID</dt>
                        <dd className="font-mono text-sm wrap-anywhere">{userAccountId}</dd>
                    </div>
                </dl>
            </div>

            <Link to="/account" className="btn btn-outline btn-primary w-full">
                Account Settings
            </Link>
        </div>
    </div>
);

export default SessionInfoCard;
