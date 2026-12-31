import { useEffect, useState, type ReactNode } from 'react';

interface TooltipProps {
    text: string;
    placement?: 'top' | 'bottom' | 'left' | 'right';
    className?: string;
    children: ReactNode;
}

const PLACEMENT_CLASS: Record<NonNullable<TooltipProps['placement']>, string> = {
    top: 'tooltip-top',
    bottom: 'tooltip-bottom',
    left: 'tooltip-left',
    right: 'tooltip-right',
};

const Tooltip = ({ text, placement = 'top', className = '', children }: TooltipProps) => {
    const [active, setActive] = useState(false);
    const [dismissed, setDismissed] = useState(false);

    useEffect(() => {
        if (!active) return;
        const dismiss = (event: KeyboardEvent) => {
            if (event.key === 'Escape') setDismissed(true);
        };
        document.addEventListener('keydown', dismiss);
        return () => document.removeEventListener('keydown', dismiss);
    }, [active]);

    const show = () => {
        setActive(true);
        setDismissed(false);
    };
    const hide = () => setActive(false);

    return (
        <div
            className={`${dismissed ? '' : `tooltip ${PLACEMENT_CLASS[placement]}`} ${className}`}
            data-tip={dismissed ? undefined : text}
            onMouseEnter={show}
            onMouseLeave={hide}
            onFocus={show}
            onBlur={hide}
        >
            {children}
        </div>
    );
};

export default Tooltip;
