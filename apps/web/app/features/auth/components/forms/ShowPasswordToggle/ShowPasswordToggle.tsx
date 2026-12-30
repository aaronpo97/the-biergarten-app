import { Button } from '@headlessui/react';

interface ShowPasswordToggleProps {
    shown: boolean;
    onToggle: () => void;
    className?: string;
}

const ShowPasswordToggle = ({ shown, onToggle, className }: ShowPasswordToggleProps) => (
    <Button
        type="button"
        onClick={onToggle}
        className={`link link-primary inline-flex min-h-7 pointer-coarse:min-h-10 items-center text-sm font-medium ${className ?? ''}`.trim()}
    >
        {shown ? 'Hide password' : 'Show password'}
    </Button>
);

export default ShowPasswordToggle;
