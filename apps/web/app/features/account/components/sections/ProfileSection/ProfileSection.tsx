import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useNavigation, useSubmit } from 'react-router';
import FormField from '../../../../../components/ui/forms/FormField';
import SubmitButton from '../../../../../components/ui/forms/SubmitButton';
import { useSectionError } from '../../../hooks/useSectionError';
import { updateProfileSchema, type UpdateProfileSchema } from '../../../schemas';
import type { SectionProps } from '../../../types';
import SectionCard from '../SectionCard/SectionCard';

const ProfileSection = ({
    firstName,
    lastName,
    dateOfBirth,
    open,
    onEdit,
    result,
}: SectionProps & { firstName: string; lastName: string; dateOfBirth: string }) => {
    const navigation = useNavigation();
    const submit = useSubmit();
    const isSubmitting = navigation.formData?.get('intent') === 'profile';

    const profileForm = useForm<UpdateProfileSchema>({
        resolver: zodResolver(updateProfileSchema),
        defaultValues: { firstName, lastName, dateOfBirth },
    });

    useSectionError(result, 'profile');

    return (
        <SectionCard
            title="Profile"
            description="Update your name and date of birth."
            open={open}
            onEdit={onEdit}
        >
            <form
                className="flex flex-col gap-2"
                onSubmit={profileForm.handleSubmit((values) =>
                    submit({ ...values, intent: 'profile' }, { method: 'post' }),
                )}
            >
                <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,14rem),1fr))] gap-2">
                    <FormField
                        id="firstName"
                        type="text"
                        autoComplete="given-name"
                        placeholder="Jane"
                        label="First Name"
                        error={profileForm.formState.errors.firstName?.message}
                        {...profileForm.register('firstName')}
                    />
                    <FormField
                        id="lastName"
                        type="text"
                        autoComplete="family-name"
                        placeholder="Doe"
                        label="Last Name"
                        error={profileForm.formState.errors.lastName?.message}
                        {...profileForm.register('lastName')}
                    />
                </div>
                <FormField
                    id="dateOfBirth"
                    type="date"
                    label="Date of Birth"
                    error={profileForm.formState.errors.dateOfBirth?.message}
                    {...profileForm.register('dateOfBirth')}
                />
                <SubmitButton
                    isSubmitting={isSubmitting}
                    idleText="Save profile"
                    submittingText="Saving…"
                />
            </form>
        </SectionCard>
    );
};

export default ProfileSection;
