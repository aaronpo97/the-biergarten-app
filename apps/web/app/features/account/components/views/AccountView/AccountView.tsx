import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router';
import { showSuccessToast } from '../../../../../components/ui/toast/toast';
import { useExclusiveOpen } from '../../../../../hooks/useExclusiveOpen';
import type { AccountSection, ActionResult } from '../../../types';
import DeleteAccountSection from '../../sections/DeleteAccountSection/DeleteAccountSection';
import EmailSection from '../../sections/EmailSection/EmailSection';
import PasswordSection from '../../sections/PasswordSection/PasswordSection';
import ProfileSection from '../../sections/ProfileSection/ProfileSection';
import UsernameSection from '../../sections/UsernameSection/UsernameSection';

interface AccountViewProps {
    username: string;
    userAccountId: string;
    firstName: string;
    lastName: string;
    email: string;
    dateOfBirth: string;
    result: ActionResult | undefined;
}

const AccountView = ({
    username,
    userAccountId,
    firstName,
    lastName,
    email,
    dateOfBirth,
    result,
}: AccountViewProps) => {
    const sections = useExclusiveOpen<AccountSection>('profile');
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
    if (toast !== handledToast) {
        // Forgets the message when the param clears, so the same message counts again.
        setHandledToast(toast);
        if (toast) {
            sections.closeAll();
            setResetKey((key) => key + 1);
        }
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
        <div className="flex-1 bg-base-200 px-[clamp(16px,2.6vw,20px)] pt-[clamp(20px,4vw,32px)] pb-[clamp(40px,8vw,64px)] tablet:max-lg:px-8">
            <div className="mx-auto flex max-w-[760px] flex-col gap-3">
                <header className="flex flex-col gap-1">
                    <h1 className="mb-2 font-serif text-form">Account Settings</h1>
                    <p className="text-base-content/70">
                        Manage your Biergarten account details, username, and password.
                    </p>
                </header>

                <ProfileSection
                    key={`profile-${resetKey}`}
                    firstName={firstName}
                    lastName={lastName}
                    dateOfBirth={dateOfBirth}
                    open={sections.isOpen('profile')}
                    onEdit={() => sections.toggle('profile')}
                    result={result}
                />

                <UsernameSection
                    key={`username-${resetKey}`}
                    username={username}
                    open={sections.isOpen('username')}
                    onEdit={() => sections.toggle('username')}
                    result={result}
                />

                <EmailSection
                    key={`email-${resetKey}`}
                    email={email}
                    open={sections.isOpen('email')}
                    onEdit={() => sections.toggle('email')}
                    result={result}
                />

                <PasswordSection
                    key={`password-${resetKey}`}
                    open={sections.isOpen('password')}
                    onEdit={() => sections.toggle('password')}
                    result={result}
                />

                <DeleteAccountSection userAccountId={userAccountId} result={result} />
            </div>
        </div>
    );
};

export default AccountView;
