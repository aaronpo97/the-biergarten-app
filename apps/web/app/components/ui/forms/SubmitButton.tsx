import { Button } from '@headlessui/react';

interface SubmitButtonProps {
    isSubmitting: boolean;
    idleText: string;
    submittingText: string;
    className?: string;
}

const SubmitButton = ({ isSubmitting, idleText, submittingText, className }: SubmitButtonProps) => {
    return (
        <Button
            type="submit"
            disabled={isSubmitting}
            className={className ?? 'btn btn-primary w-full mt-2'}
        >
            {/* Both labels share one grid cell, so the button keeps its width while loading. */}
            <span className="grid">
                <span className={`col-start-1 row-start-1 ${isSubmitting ? 'invisible' : ''}`}>
                    {idleText}
                </span>
                <span
                    className={`col-start-1 row-start-1 flex items-center justify-center gap-2 ${isSubmitting ? '' : 'invisible'}`}
                >
                    <span className="loading loading-spinner loading-sm" aria-hidden="true" />
                    {submittingText}
                </span>
            </span>
        </Button>
    );
};

export default SubmitButton;
