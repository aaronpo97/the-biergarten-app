import type { ReactNode } from 'react';

interface PanelCardProps {
    title: string;
    aside?: ReactNode;
    children: ReactNode;
}

const PanelCard = ({ title, aside, children }: PanelCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-3 p-4 sm:p-6">
            <div className="flex flex-wrap items-baseline justify-between gap-x-3 gap-y-1">
                <h2 className="card-title m-0 line-clamp-2 text-lg leading-tight">{title}</h2>
                {aside && <span className="text-sm text-base-content/70">{aside}</span>}
            </div>
            {children}
        </div>
    </div>
);

export default PanelCard;
