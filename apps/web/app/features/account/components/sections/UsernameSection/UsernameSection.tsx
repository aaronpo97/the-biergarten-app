import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useNavigation, useSubmit } from 'react-router';
import FormField from '../../../../../components/ui/forms/FormField';
import SubmitButton from '../../../../../components/ui/forms/SubmitButton';
import { useSectionError } from '../../../hooks/useSectionError';
import { updateUsernameSchema, type UpdateUsernameSchema } from '../../../schemas';
import type { SectionProps } from '../../../types';
import SectionCard from '../SectionCard/SectionCard';

const UsernameSection = ({
    username,
    open,
    onEdit,
    result,
}: SectionProps & { username: string }) => {
    const navigation = useNavigation();
    const submit = useSubmit();
    const isSubmitting = navigation.formData?.get('intent') === 'username';

    const usernameForm = useForm<UpdateUsernameSchema>({
        resolver: zodResolver(updateUsernameSchema),
        defaultValues: { newUsername: username },
    });

    useSectionError(result, 'username');

    return (
        <SectionCard
            title="Username"
            description="Change the username you sign in with."
            open={open}
            onEdit={onEdit}
        >
            <form
                className="flex flex-col gap-2"
                onSubmit={usernameForm.handleSubmit((values) =>
                    submit({ ...values, intent: 'username' }, { method: 'post' }),
                )}
            >
                <FormField
                    id="newUsername"
                    type="text"
                    placeholder={username}
                    label="New Username"
                    error={usernameForm.formState.errors.newUsername?.message}
                    {...usernameForm.register('newUsername')}
                />
                <SubmitButton
                    isSubmitting={isSubmitting}
                    idleText="Update Username"
                    submittingText="Saving…"
                />
            </form>
        </SectionCard>
    );
};

export default UsernameSection;
