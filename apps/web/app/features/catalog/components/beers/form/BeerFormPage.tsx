import type { ReactNode } from 'react';
import { Link } from 'react-router';
import { NavArrowLeft } from 'iconoir-react';

interface BeerFormPageProps {
    title: string;
    /** The name of the beer or brewery that the page is about. */
    subtitle?: string;
    back?: { to: string; label: string };
    children: ReactNode;
}

/** The narrow column that the add and edit beer pages share. */
const BeerFormPage = ({ title, subtitle, back, children }: BeerFormPageProps) => (
    <div className="min-h-dvh bg-base-200 px-[clamp(1rem,2.6vw,1.25rem)] pt-[clamp(1.25rem,4vw,2rem)] pb-[clamp(2.5rem,8vw,4rem)]">
        <div className="mx-auto flex max-w-[39.5rem] flex-col gap-4">
            {back && (
                <Link
                    to={back.to}
                    className="btn h-auto min-h-9 max-w-full justify-start gap-1.5 self-start border-base-300 bg-base-300 py-1 pr-3 pl-2 text-left"
                >
                    <NavArrowLeft
                        className="size-4 shrink-0"
                        strokeWidth={2.5}
                        aria-hidden="true"
                    />
                    <span className="min-w-0 wrap-anywhere">{back.label}</span>
                </Link>
            )}
            <div className="mt-2 flex flex-col gap-2">
                <h1 className="m-0 font-serif text-form">{title}</h1>
                {subtitle && (
                    <h2 className="m-0 text-xl leading-snug font-semibold text-base-content/70">
                        {subtitle}
                    </h2>
                )}
            </div>
            {children}
        </div>
    </div>
);

export default BeerFormPage;
