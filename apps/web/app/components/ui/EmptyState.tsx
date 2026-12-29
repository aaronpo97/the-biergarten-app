import type { ReactNode } from 'react';

interface EmptyStateProps {
    /** One sentence that says what is missing. */
    children: ReactNode;
    /** Offered only when the reader can fix the gap. */
    action?: ReactNode;
}

const EmptyState = ({ children, action }: EmptyStateProps) => (
    <div className="card card-border border-dashed border-base-content/20 bg-base-100">
        <div className="card-body items-center gap-3 p-4 text-center sm:p-5">
            <p className="m-0 text-base-content/70">{children}</p>
            {action}
        </div>
    </div>
);

export default EmptyState;
