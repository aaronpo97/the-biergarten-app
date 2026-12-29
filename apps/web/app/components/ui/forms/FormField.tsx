import { useId } from 'react';

type FormFieldProps = React.InputHTMLAttributes<HTMLInputElement> & {
    label: string;
    error?: string;
    hint?: string;
    labelClassName?: string;
    inputClassName?: string;
    hintClassName?: string;
};

const FormField = ({
    label,
    error,
    hint,
    className,
    labelClassName,
    inputClassName,
    hintClassName,
    ...inputProps
}: FormFieldProps) => {
    const generatedId = useId();
    const inputId = inputProps.id ?? generatedId;
    const descriptionId = `${inputId}-description`;
    const description = error || hint;
    const describedBy =
        [inputProps['aria-describedby'], description ? descriptionId : undefined]
            .filter(Boolean)
            .join(' ') || undefined;

    return (
        <div className={className ?? 'space-y-1'}>
            <label
                htmlFor={inputId}
                className={labelClassName ?? 'label text-sm font-semibold text-base-content'}
            >
                {label}
            </label>

            <input
                {...inputProps}
                id={inputId}
                aria-invalid={error ? true : inputProps['aria-invalid']}
                aria-describedby={describedBy}
                className={
                    inputClassName ?? `input h-11 w-full text-base ${error ? 'input-error' : ''}`
                }
            />

            {description && (
                <p
                    id={descriptionId}
                    role={error ? 'alert' : undefined}
                    className={
                        hintClassName ??
                        (error ? 'text-xs text-error' : 'text-xs text-[var(--color-muted)]')
                    }
                >
                    {description}
                </p>
            )}
        </div>
    );
};

export default FormField;
