import { data, redirect } from 'react-router';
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

    let details = { firstName: '', lastName: '', email: '', dateOfBirth: '' };
    try {
        const account = await getUserAccount(auth.accessToken);
        details = {
            firstName: account.firstName,
            lastName: account.lastName,
            email: account.email,
            // Trim the backend's ISO datetime down to the yyyy-MM-dd a date input expects.
            dateOfBirth: account.dateOfBirth.slice(0, 10),
        };
    } catch {
        // Fall through with blank fields; the update forms still work standalone.
    }

    return data(
        { username: auth.username, userAccountId: auth.userAccountId, ...details },
        setCookieHeaders(setCookie),
    );
};

const redirectWithToast = (message: string, headers?: HeadersInit) =>
    redirect(`/account?toast=${encodeURIComponent(message)}`, headers ? { headers } : undefined);

export const action = async ({ request }: Route.ActionArgs) => {
    const { auth, session, setCookie } = await requireAuth(request);
    const refreshHeaders = setCookie ? { 'Set-Cookie': setCookie } : undefined;
    const formData = await request.formData();
    const intent = formData.get('intent');

    switch (intent) {
        case 'delete': {
            try {
                await deleteAccount(auth.accessToken);
            } catch (err) {
                return {
                    intent: 'delete' as const,
                    error: err instanceof Error ? err.message : 'Failed to delete account.',
                };
            }
            return redirect('/', { headers: { 'Set-Cookie': await destroySession(session) } });
        }

        case 'username': {
            const result = updateUsernameSchema.safeParse({
                newUsername: formData.get('newUsername'),
            });
            if (!result.success) return { intent, error: result.error.issues[0].message } as const;

            try {
                const payload = await updateUsername(auth.accessToken, result.data.newUsername);
                session.set('username', payload.username);
                return redirectWithToast('Username updated successfully.', {
                    'Set-Cookie': await commitSession(session),
                });
            } catch (err) {
                return {
                    intent,
                    error: err instanceof Error ? err.message : 'Failed to update username.',
                } as const;
            }
        }

        case 'email': {
            const result = updateEmailSchema.safeParse({ newEmail: formData.get('newEmail') });
            if (!result.success) return { intent, error: result.error.issues[0].message } as const;

            try {
                const payload = await updateEmail(auth.accessToken, result.data.newEmail);
                return redirectWithToast(
                    payload.emailConfirmed
                        ? 'Email updated successfully.'
                        : 'Email updated. Please re-confirm your new address.',
                    refreshHeaders,
                );
            } catch (err) {
                return {
                    intent,
                    error: err instanceof Error ? err.message : 'Failed to update email.',
                } as const;
            }
        }

        case 'profile': {
            const result = updateProfileSchema.safeParse({
                firstName: formData.get('firstName'),
                lastName: formData.get('lastName'),
                dateOfBirth: formData.get('dateOfBirth'),
            });
            if (!result.success) return { intent, error: result.error.issues[0].message } as const;

            try {
                await updateProfile(
                    auth.accessToken,
                    result.data.firstName,
                    result.data.lastName,
                    result.data.dateOfBirth,
                );
                return redirectWithToast('Profile updated successfully.', refreshHeaders);
            } catch (err) {
                return {
                    intent,
                    error: err instanceof Error ? err.message : 'Failed to update profile.',
                } as const;
            }
        }

        case 'password': {
            const result = updatePasswordSchema.safeParse({
                currentPassword: formData.get('currentPassword'),
                newPassword: formData.get('newPassword'),
                confirmNewPassword: formData.get('confirmNewPassword'),
            });
            if (!result.success) return { intent, error: result.error.issues[0].message } as const;

            try {
                await updatePassword(
                    auth.accessToken,
                    result.data.currentPassword,
                    result.data.newPassword,
                );
                return redirectWithToast('Password changed successfully.', refreshHeaders);
            } catch (err) {
                return {
                    intent,
                    error: err instanceof Error ? err.message : 'Failed to update password.',
                } as const;
            }
        }

        default:
            throw data('Unknown request.', { status: 400 });
    }
};

const AccountPage = ({ loaderData, actionData }: Route.ComponentProps) => (
    <AccountView {...loaderData} result={actionData as ActionResult | undefined} />
);

export default AccountPage;
