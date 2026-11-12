import type { ReactNode } from 'react';

interface EmptyStateProps {
    children: ReactNode;
}

const EmptyState = ({ children }: EmptyStateProps) => (
    <div className="border border-dashed border-base-content/20 rounded-field p-5 text-center text-base-content/70">
        {children}
    </div>
);

export default EmptyState;
