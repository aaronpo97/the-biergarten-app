import { data } from 'react-router';
import { requireAuth, setCookieHeaders } from '../../auth/auth.server';
import AuthFlowDemoCard from '../components/dashboard/AuthFlowDemoCard/AuthFlowDemoCard';
import SessionInfoCard from '../components/dashboard/SessionInfoCard/SessionInfoCard';
import type { Route } from './+types/dashboard';

export const meta = ({}: Route.MetaArgs) => {
    return [
        { title: 'Dashboard | The Biergarten App' },
        {
            name: 'description',
            content: 'Your Biergarten dashboard with your activity and quick links.',
        },
    ];
};

export const loader = async ({ request }: Route.LoaderArgs) => {
    const { auth, setCookie } = await requireAuth(request);
    return data(
        { username: auth.username, userAccountId: auth.userAccountId },
        setCookieHeaders(setCookie),
    );
};

const Dashboard = ({ loaderData }: Route.ComponentProps) => {
    const { username, userAccountId } = loaderData;

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="mx-auto max-w-7xl px-5 pt-6 sm:pt-10 pb-10 space-y-6">
                <SessionInfoCard username={username} userAccountId={userAccountId} />
                <AuthFlowDemoCard />
            </div>
        </div>
    );
};

export default Dashboard;
