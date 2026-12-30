import { data } from 'react-router';
import { requireAuth, setCookieHeaders } from '../../auth/auth.server';
import DashboardView from '../components/views/DashboardView/DashboardView';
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

const Dashboard = ({ loaderData }: Route.ComponentProps) => <DashboardView {...loaderData} />;

export default Dashboard;
