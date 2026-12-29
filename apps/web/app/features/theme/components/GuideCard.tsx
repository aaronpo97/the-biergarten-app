import type { ReactNode } from 'react';

const GuideCard = ({ title, children }: { title: string; children: ReactNode }) => (
    <section className="card min-w-0 bg-base-100 shadow">
        <div className="card-body gap-3 p-4">
            <h2 className="card-title m-0 text-lg leading-tight">{title}</h2>
            {children}
        </div>
    </section>
);

export default GuideCard;
