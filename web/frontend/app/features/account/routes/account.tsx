import { Settings } from 'iconoir-react';
import { useEffect, useReducer, useState } from 'react';
import { data, Link, redirect, useSearchParams } from 'react-router';
import { showSuccessToast } from '../../../components/ui/toast/toast';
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
import DeleteAccountSection from '../components/sections/DeleteAccountSection/DeleteAccountSection';
import EmailSection from '../components/sections/EmailSection/EmailSection';
import PasswordSection from '../components/sections/PasswordSection/PasswordSection';
import ProfileSection from '../components/sections/ProfileSection/ProfileSection';
import UsernameSection from '../components/sections/UsernameSection/UsernameSection';
import {
    updateEmailSchema,
    updatePasswordSchema,
    updateProfileSchema,
    updateUsernameSchema,
} from '../schemas';
import { initialSectionState, sectionReducer } from '../state';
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

const AccountPage = ({ loaderData, actionData }: Route.ComponentProps) => {
    const { username, userAccountId, firstName, lastName, email, dateOfBirth } = loaderData;
    const result = actionData as ActionResult | undefined;

    const [sections, dispatch] = useReducer(sectionReducer, initialSectionState);
    // Bumped once per successful update so the section subtree below remounts
    // with fresh `key`s, picking up the new loader values (and, for
    // PasswordSection, clearing fields that have no persisted value to key
    // off) without needing an effect to imperatively reset each form.
    const [resetKey, setResetKey] = useState(0);
    const [searchParams, setSearchParams] = useSearchParams();
    const toast = searchParams.get('toast');

    // Collapsing the sections and bumping resetKey are state adjustments in
    // response to a changed prop (the `toast` search param), so they happen
    // directly during render - React's documented alternative to an effect
    // for this case - guarded by `handledToast` so it only runs once per
    // redirect. Showing the toast and clearing the param are genuine side
    // effects on an external system (react-hot-toast, the URL) and stay in
    // the effect below.
    const [handledToast, setHandledToast] = useState<string | null>(null);
    if (toast && toast !== handledToast) {
        setHandledToast(toast);
        dispatch({ type: 'CLOSE_ALL' });
        setResetKey((key) => key + 1);
    }

    useEffect(() => {
        if (!toast) return;
        showSuccessToast(toast);
        setSearchParams(
            (prev) => {
                const next = new URLSearchParams(prev);
                next.delete('toast');
                return next;
            },
            { replace: true },
        );
    }, [toast, setSearchParams]);

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="mx-auto max-w-7xl px-5 pt-6 sm:pt-10 pb-10 space-y-6">
                <div className="flex items-center gap-3">
                    <Settings className="size-7" aria-hidden="true" />
                    <div>
                        <h1 className="font-serif text-4xl sm:text-5xl font-bold leading-tight">
                            Account Settings
                        </h1>
                        <p className="text-base-content/70">
                            Manage the account details for{' '}
                            <span className="font-mono">{username}</span>
                        </p>
                    </div>
                </div>

                <UsernameSection
                    key={`username-${resetKey}`}
                    username={username}
                    open={sections.usernameOpen}
                    onToggle={() => dispatch({ type: 'TOGGLE_USERNAME_VISIBILITY' })}
                    result={result}
                />

                <EmailSection
                    key={`email-${resetKey}`}
                    email={email}
                    open={sections.emailOpen}
                    onToggle={() => dispatch({ type: 'TOGGLE_EMAIL_VISIBILITY' })}
                    result={result}
                />

                <ProfileSection
                    key={`profile-${resetKey}`}
                    firstName={firstName}
                    lastName={lastName}
                    dateOfBirth={dateOfBirth}
                    open={sections.profileOpen}
                    onToggle={() => dispatch({ type: 'TOGGLE_PROFILE_VISIBILITY' })}
                    result={result}
                />

                <PasswordSection
                    key={`password-${resetKey}`}
                    open={sections.passwordOpen}
                    onToggle={() => dispatch({ type: 'TOGGLE_PASSWORD_VISIBILITY' })}
                    result={result}
                />

                <DeleteAccountSection userAccountId={userAccountId} result={result} />

                <Link
                    to="/dashboard"
                    className="link link-hover text-sm text-base-content/70 inline-block"
                >
                    ← Back to dashboard
                </Link>
            </div>
        </div>
    );
};

export default AccountPage;
