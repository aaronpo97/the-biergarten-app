import { useEffect, useRef, type ReactNode } from 'react';

interface SectionCardProps {
    title: string;
    description: string;
    open: boolean;
    onEdit: () => void;
    children: ReactNode;
}

const SectionCard = ({ title, description, open, onEdit, children }: SectionCardProps) => {
    const bodyRef = useRef<HTMLDivElement>(null);
    const editRequested = useRef(false);

    // The Edit button leaves the page when the section opens, so focus moves into the form.
    // A section that is open on first load does not take focus.
    useEffect(() => {
        if (!open || !editRequested.current) return;
        editRequested.current = false;
        bodyRef.current?.querySelector('input')?.focus();
    }, [open]);

    return (
        <section className="card bg-base-100 shadow">
            <div className="card-body gap-2 p-4">
                <div>
                    <h2 className="card-title text-lg leading-tight">{title}</h2>
                    <p className="mt-1 text-base text-base-content/70">{description}</p>
                </div>
                {open ? (
                    <div ref={bodyRef}>{children}</div>
                ) : (
                    <button
                        type="button"
                        className="btn btn-outline btn-primary w-full"
                        aria-label={`Edit ${title.toLowerCase()}`}
                        onClick={() => {
                            editRequested.current = true;
                            onEdit();
                        }}
                    >
                        Edit
                    </button>
                )}
            </div>
        </section>
    );
};

export default SectionCard;
