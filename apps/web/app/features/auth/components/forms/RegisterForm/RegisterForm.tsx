import { Button } from '@headlessui/react';
import SubmitButton from '../../../../../components/ui/forms/SubmitButton';
import type { RegisterWizard } from '../../../hooks/useRegisterWizard';
import { useShowPassword } from '../../../hooks/useShowPassword';
import { minimumAgeYears } from '../../../schemas';
import AuthField from '../AuthField/AuthField';
import { authButtonClassName } from '../authButtonClassName';
import ShowPasswordToggle from '../ShowPasswordToggle/ShowPasswordToggle';

interface RegisterFormProps {
    wizard: RegisterWizard;
    submitting: boolean;
    /** Submit failures, shown above the buttons. */
    errorAlert?: React.ReactNode;
}

const RegisterForm = ({ wizard, submitting, errorAlert }: RegisterFormProps) => {
    const { shown: showPassword, toggle: toggleShowPassword } = useShowPassword();
    const { step, isLastStep, canGoBack, register, formState } = wizard;
    const { errors } = formState;

    return (
        <form onSubmit={wizard.onSubmit} className="flex flex-col gap-2" noValidate>
            {step === 1 && (
                <div className="flex flex-col gap-2">
                    <AuthField
                        id="username"
                        type="text"
                        autoComplete="username"
                        label="Username"
                        hint="3-64 characters, alphanumeric and . _ -"
                        error={errors.username?.message}
                        {...register('username')}
                    />

                    <AuthField
                        id="email"
                        type="email"
                        autoComplete="email"
                        label="Email"
                        error={errors.email?.message}
                        {...register('email')}
                    />
                </div>
            )}

            {step === 2 && (
                <div className="flex flex-col gap-2">
                    <div className="grid grid-cols-1 gap-2 xs:grid-cols-2">
                        <AuthField
                            id="firstName"
                            type="text"
                            autoComplete="given-name"
                            label="First name"
                            error={errors.firstName?.message}
                            {...register('firstName')}
                        />

                        <AuthField
                            id="lastName"
                            type="text"
                            autoComplete="family-name"
                            label="Last name"
                            error={errors.lastName?.message}
                            {...register('lastName')}
                        />
                    </div>

                    <AuthField
                        id="dateOfBirth"
                        type="date"
                        label="Date of birth"
                        hint={`Must be ${minimumAgeYears} years or older.`}
                        error={errors.dateOfBirth?.message}
                        {...register('dateOfBirth')}
                    />
                </div>
            )}

            {step === 3 && (
                <div className="flex flex-col gap-2">
                    {/* The toggle shows in the label row, and follows the input in tab order. */}
                    <div className="relative">
                        <AuthField
                            id="password"
                            type={showPassword ? 'text' : 'password'}
                            autoComplete="new-password"
                            label="Password"
                            hint="8+ chars: uppercase, lowercase, digit, special character"
                            error={errors.password?.message}
                            {...register('password')}
                        />
                        <ShowPasswordToggle
                            shown={showPassword}
                            onToggle={toggleShowPassword}
                            className="absolute top-0 right-0"
                        />
                    </div>

                    <AuthField
                        id="confirmPassword"
                        type={showPassword ? 'text' : 'password'}
                        autoComplete="new-password"
                        label="Confirm password"
                        error={errors.confirmPassword?.message}
                        {...register('confirmPassword')}
                    />
                </div>
            )}

            {errorAlert}

            <div className="mt-2 flex gap-2">
                {canGoBack && (
                    <Button
                        type="button"
                        onClick={wizard.back}
                        className={`${authButtonClassName} btn-outline`}
                    >
                        Back
                    </Button>
                )}

                <div className="flex-1">
                    <SubmitButton
                        isSubmitting={submitting}
                        idleText={isLastStep ? 'Create account' : 'Continue'}
                        submittingText="Creating account…"
                        className={`${authButtonClassName} w-full`}
                    />
                </div>
            </div>
        </form>
    );
};

export default RegisterForm;
