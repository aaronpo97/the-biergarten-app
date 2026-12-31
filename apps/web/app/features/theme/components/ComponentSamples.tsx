import { useState, type ReactNode } from 'react';
import GuideCard from './GuideCard';

const FLAVOURS = ['Any', 'Malty', 'Balanced', 'Hoppy'];

const BADGES = ['Ordinary Bitter', 'On tap', '4.8% ABV'];

const ALERTS = [
    { text: 'Sign in to comment on beers.', className: 'alert-info' },
    { text: 'Your email address has been verified.', className: 'alert-success' },
    { text: 'Confirm your email to add beers.', className: 'alert-warning' },
    { text: 'That username is already taken.', className: 'alert-error' },
];

// Static copies of the toasts that ToastProvider draws.
const TOASTS = [
    {
        text: 'Profile updated successfully.',
        icon: '✓',
        iconClass: 'bg-success text-success-content',
    },
    { text: 'Something went wrong', icon: '✕', iconClass: 'bg-error text-error-content' },
    { text: 'Heads up: check your email' },
];

const BUTTON = 'btn btn-sm control-compact px-3';

const Sample = ({ title, children }: { title: string; children: ReactNode }) => (
    <div className="flex flex-col gap-2 border-t border-base-300 pt-3">
        <h3 className="m-0 font-sans! text-sm font-semibold">{title}</h3>
        {children}
    </div>
);

const ComponentSamples = () => {
    const [flavour, setFlavour] = useState(FLAVOURS[0]);

    return (
        <GuideCard title="Components">
            <Sample title="Buttons">
                <div className="flex flex-wrap gap-2">
                    <button type="button" className={`${BUTTON} btn-primary`}>
                        Check in
                    </button>
                    <button type="button" className={`${BUTTON} btn-secondary`}>
                        Save
                    </button>
                    <button type="button" className={`${BUTTON} btn-outline btn-primary`}>
                        Want to try
                    </button>
                    <button type="button" className={`${BUTTON} border-base-300 bg-base-300`}>
                        Share
                    </button>
                    <button type="button" className={`${BUTTON} btn-error`}>
                        Delete beer
                    </button>
                </div>
            </Sample>

            <Sample title="Button group">
                <div role="group" aria-label="Flavour" className="join max-w-full">
                    {FLAVOURS.map((option) => (
                        <button
                            key={option}
                            type="button"
                            aria-pressed={flavour === option}
                            className={`${BUTTON} join-item btn-primary ${flavour === option ? '' : 'btn-outline'}`}
                            onClick={() => setFlavour(option)}
                        >
                            {option}
                        </button>
                    ))}
                </div>
            </Sample>

            <Sample title="Badges">
                <div className="flex flex-wrap gap-2">
                    {BADGES.map((badge) => (
                        <span key={badge} className="badge border-base-300 bg-base-300 text-xs">
                            {badge}
                        </span>
                    ))}
                </div>
            </Sample>

            <Sample title="Field">
                <label className="flex flex-col gap-1 text-sm font-semibold">
                    Brewery
                    <input
                        type="text"
                        defaultValue="Round Grove Brewery"
                        className="input w-full text-base font-normal"
                    />
                </label>
            </Sample>

            <Sample title="Alerts">
                <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,14rem),1fr))] gap-2">
                    {ALERTS.map((alert) => (
                        <div
                            key={alert.text}
                            className={`alert rounded-lg px-3 py-2 text-sm ${alert.className}`}
                        >
                            <span>{alert.text}</span>
                        </div>
                    ))}
                </div>
            </Sample>

            <Sample title="Toasts, top right for 3.5 seconds">
                <div className="flex flex-wrap items-center gap-3">
                    {TOASTS.map((toast) => (
                        <div
                            key={toast.text}
                            className="flex max-w-full items-center gap-2 rounded-box border border-base-300 bg-base-100 p-3 text-sm shadow-lg"
                        >
                            {toast.icon && (
                                <span
                                    aria-hidden="true"
                                    className={`flex size-5 shrink-0 items-center justify-center rounded-full text-xs font-bold ${toast.iconClass}`}
                                >
                                    {toast.icon}
                                </span>
                            )}
                            <span>{toast.text}</span>
                        </div>
                    ))}
                </div>
            </Sample>
        </GuideCard>
    );
};

export default ComponentSamples;
