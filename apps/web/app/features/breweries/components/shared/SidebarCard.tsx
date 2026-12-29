import type { ReactNode } from 'react';

interface SidebarCardProps {
    title: string;
    /** Sits at the end of the heading row. */
    aside?: ReactNode;
    /** Stacks the children with no gap, for rows that draw their own dividers. */
    divided?: boolean;
    className?: string;
    children: ReactNode;
}

const SidebarCard = ({ title, aside, divided, className = '', children }: SidebarCardProps) => {
    const heading = <h2 className="card-title m-0 line-clamp-2 text-lg leading-tight">{title}</h2>;

    return (
        <div className="card min-w-0 bg-base-100 shadow">
            <div className={`card-body p-4 ${divided ? 'gap-0' : 'gap-3'} ${className}`}>
                {aside ? (
                    <div className="flex flex-wrap items-center justify-between gap-2">
                        {heading}
                        {aside}
                    </div>
                ) : (
                    heading
                )}
                {children}
            </div>
        </div>
    );
};

export default SidebarCard;
