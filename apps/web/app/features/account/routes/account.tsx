import { data, redirect } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import {
    commitSession,
    deleteAccount,
    destroySession,
    getUserAccount,
    requireAuth,
    setCookieHeaders,
    updateEmail,
    updatePassword,
    updateProfile,
    updateUsername,
} from '../../auth/auth.server';
import AccountView from '../components/views/AccountView/AccountView';
import {
    updateEmailSchema,
    updatePasswordSchema,
    updateProfileSchema,
    updateUsernameSchema,
} from '../schemas';
import { loadAccountDetails } from '../loadAccountDetails';
import type { ActionResult } from '../types';

import type { Route } from './+types/account';

export const meta = ({}: Route.MetaArgs) => [
    { title: 'Account Settings | The Biergarten App' },
    {
        name: 'description',
        content: 'Manage your Biergarten account details, username, and password.',
    },
];

export const loader = async ({ request }: Route.LoaderArgs) => {
    const { auth, setCookie } = await requireAuth(request);

    const details = await loadAccountDetails(
        () => getUserAccount(auth.accessToken),
        setCookieHeaders(setCookie)?.headers,
    );

    return data(
        { username: auth.username, userAccountId: auth.userAccountId, ...details },
        setCookieHeaders(setCookie),
    );
};

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);

const redirectWithToast = (message: string, headers?: HeadersInit) =>
    redirect(`/account?toast=${encodeURIComponent(message)}`, headers ? { headers } : undefined);

/** Runs one account operation, and turns its error into the result that the form shows. */
const attempt = async <I extends string, T>(intent: I, fallback: string, run: () => Promise<T>) => {
    try {
        return await run();
    } catch (err) {
        return { intent, error: err instanceof Error ? err.message : fallback };
    }
};

export const action = async ({ request }: Route.ActionArgs) => {
    const { auth, session, setCookie } = await requireAuth(request);
    const refreshHeaders = setCookieHeaders(setCookie)?.headers;
    const formData = await request.formData();
    const intent = formData.get('intent');

    switch (intent) {
        case 'delete': {
            const failed = await attempt('delete', 'Failed to delete account.', () =>
                deleteAccount(auth.accessToken),
            );
            if (failed) return failed;
            return redirect('/', { headers: { 'Set-Cookie': await destroySession(session) } });
        }

        case 'username': {
            const result = updateUsernameSchema.safeParse({
                newUsername: formData.get('newUsername'),
            });
            if (!result.success) return { intent, error: result.error.issues[0].message } as const;

            return attempt(intent, 'Failed to update username.', async () => {
                const payload = await updateUsername(auth.accessToken, result.data.newUsername);
                session.set('username', payload.username);
                return redirectWithToast('Username updated successfully.', {
                    'Set-Cookie': await commitSession(session),
                });
            });
        }

        case 'email': {
            const result = updateEmailSchema.safeParse({ newEmail: formData.get('newEmail') });
            if (!result.success) return { intent, error: result.error.issues[0].message } as const;

            return attempt(intent, 'Failed to update email.', async () => {
                const payload = await updateEmail(auth.accessToken, result.data.newEmail);
                return redirectWithToast(
                    payload.emailConfirmed
                        ? 'Email updated successfully.'
                        : 'Email updated. Please re-confirm your new address.',
                    refreshHeaders,
                );
            });
        }

        case 'profile': {
            const result = updateProfileSchema.safeParse({
                firstName: formData.get('firstName'),
                lastName: formData.get('lastName'),
                dateOfBirth: formData.get('dateOfBirth'),
            });
            if (!result.success) return { intent, error: result.error.issues[0].message } as const;

            return attempt(intent, 'Failed to update profile.', async () => {
                await updateProfile(
                    auth.accessToken,
                    result.data.firstName,
                    result.data.lastName,
                    result.data.dateOfBirth,
                );
                return redirectWithToast('Profile updated successfully.', refreshHeaders);
            });
        }

        case 'password': {
            const result = updatePasswordSchema.safeParse({
                currentPassword: formData.get('currentPassword'),
                newPassword: formData.get('newPassword'),
                confirmNewPassword: formData.get('confirmNewPassword'),
            });
            if (!result.success) return { intent, error: result.error.issues[0].message } as const;

            return attempt(intent, 'Failed to update password.', async () => {
                await updatePassword(
                    auth.accessToken,
                    result.data.currentPassword,
                    result.data.newPassword,
                );
                return redirectWithToast('Password changed successfully.', refreshHeaders);
            });
        }

        default:
            throw data('Unknown request.', { status: 400 });
    }
};

const AccountPage = ({ loaderData, actionData }: Route.ComponentProps) => (
    <AccountView {...loaderData} result={actionData as ActionResult | undefined} />
);

export default AccountPage;
