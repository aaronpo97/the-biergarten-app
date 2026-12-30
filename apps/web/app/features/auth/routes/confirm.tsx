import { data } from 'react-router';
import { confirmEmail, requireAuth, setCookieHeaders } from '../auth.server';
import ConfirmFailure from '../components/feedback/ConfirmFailure/ConfirmFailure';
import ConfirmSuccess from '../components/feedback/ConfirmSuccess/ConfirmSuccess';
import ConfirmCard from '../components/layout/ConfirmCard/ConfirmCard';
import type { Route } from './+types/confirm';

export const meta = ({}: Route.MetaArgs) => {
    return [
        { title: 'Confirm Email | The Biergarten App' },
        {
            name: 'description',
            content: 'Confirm your email address to finish setting up your Biergarten account.',
        },
    ];
};

export const loader = async ({ request }: Route.LoaderArgs) => {
    const { auth, setCookie } = await requireAuth(request);
    const headers = setCookieHeaders(setCookie);
    const url = new URL(request.url);
    const token = url.searchParams.get('token');

    if (!token) {
        return data({ success: false as const, error: 'Missing confirmation token.' }, headers);
    }

    try {
        const payload = await confirmEmail(token, auth.accessToken);
        return data({ success: true as const, confirmedDate: payload.confirmedDate }, headers);
    } catch (err) {
        return data(
            {
                success: false as const,
                error: err instanceof Error ? err.message : 'Confirmation failed.',
            },
            headers,
        );
    }
};

const Confirm = ({ loaderData }: Route.ComponentProps) => {
    return (
        <main className="flex flex-1 items-center justify-center bg-base-200 p-[clamp(1.25rem,6vw,3rem)]">
            <ConfirmCard>
                {loaderData.success ? (
                    <ConfirmSuccess confirmedDate={loaderData.confirmedDate} />
                ) : (
                    <ConfirmFailure error={loaderData.error} />
                )}
            </ConfirmCard>
        </main>
    );
};

export default Confirm;
