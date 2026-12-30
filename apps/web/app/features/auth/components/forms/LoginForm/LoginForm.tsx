import { BaseSyntheticEvent } from 'react';
import { FormState, UseFormRegister } from 'react-hook-form';
import SubmitButton from '../../../../../components/ui/forms/SubmitButton';
import { useShowPassword } from '../../../hooks/useShowPassword';
import type { LoginSchema } from '../../../schemas';
import AuthField from '../AuthField/AuthField';
import { authButtonClassName } from '../authButtonClassName';
import ShowPasswordToggle from '../ShowPasswordToggle/ShowPasswordToggle';

interface LoginFormProps {
    onSubmit: (e?: BaseSyntheticEvent) => Promise<Awaited<void> | undefined>;
    formState: FormState<LoginSchema>;
    register: UseFormRegister<LoginSchema>;
    submitting: boolean;
    /** Submit failure, shown above the submit button. */
    errorAlert?: React.ReactNode;
}

const LoginForm = (props: LoginFormProps) => {
    const { shown: showPassword, toggle: toggleShowPassword } = useShowPassword();

    return (
        <form onSubmit={props.onSubmit} className="flex flex-col gap-2">
            <AuthField
                id="username"
                type="text"
                autoComplete="username"
                label="Username"
                error={props.formState.errors.username?.message}
                {...props.register('username')}
            />

            {/* The toggle shows in the label row, and follows the input in tab order. */}
            <div className="relative">
                <AuthField
                    id="password"
                    type={showPassword ? 'text' : 'password'}
                    autoComplete="current-password"
                    label="Password"
                    error={props.formState.errors.password?.message}
                    {...props.register('password')}
                />
                <ShowPasswordToggle
                    shown={showPassword}
                    onToggle={toggleShowPassword}
                    className="absolute top-0 right-0"
                />
            </div>

            {props.errorAlert}

            <SubmitButton
                isSubmitting={props.submitting}
                idleText="Sign in"
                submittingText="Signing in…"
                className={`${authButtonClassName} mt-2 w-full`}
            />
        </form>
    );
};

export default LoginForm;
