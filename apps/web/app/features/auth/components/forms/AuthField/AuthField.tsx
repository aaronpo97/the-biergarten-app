import type { ComponentProps } from 'react';
import FormField from '../../../../../components/ui/forms/FormField';

type AuthFieldProps = ComponentProps<typeof FormField>;

/** `FormField` at the size the sign-in and registration cards use. */
const AuthField = (props: AuthFieldProps) => (
    <FormField
        labelClassName="flex min-h-7 pointer-coarse:min-h-10 items-center text-sm font-semibold"
        inputClassName={`input h-9 w-full text-base pointer-coarse:h-10 ${props.error ? 'input-error' : ''}`}
        {...props}
    />
);

export default AuthField;
