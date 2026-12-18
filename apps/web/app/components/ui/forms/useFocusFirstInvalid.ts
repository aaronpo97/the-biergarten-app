import { useEffect, type RefObject } from 'react';

/**
 * Moves focus to the first field marked `aria-invalid="true"` each time `errors` changes.
 * Forms validated on the server re-render with errors after navigation, so without this the
 * focus stays on the page body and keyboard and screen reader users do not hear the error.
 */
export const useFocusFirstInvalid = (
    formRef: RefObject<HTMLFormElement | null>,
    errors: unknown,
) => {
    useEffect(() => {
        if (!errors) return;
        formRef.current?.querySelector<HTMLElement>('[aria-invalid="true"]')?.focus();
    }, [formRef, errors]);
};
