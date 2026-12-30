import type { ReactNode } from 'react';

interface SectionHeadingProps {
    title: string;
    children: ReactNode;
}

const SectionHeading = ({ title, children }: SectionHeadingProps) => (
    <div className="mt-2 flex flex-wrap items-center justify-between gap-2">
        <h2 className="m-0 font-serif text-section">{title}</h2>
        <p className="m-0 text-base-content/70">{children}</p>
    </div>
);

export default SectionHeading;
