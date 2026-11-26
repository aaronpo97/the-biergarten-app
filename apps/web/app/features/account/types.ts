// Success never reaches the component as action data - every intent redirects
// back to this route (with a `?toast=` message) instead of returning a
// payload, so the only shape an action can hand back here is an error.
export interface ActionResult {
    intent: 'username' | 'email' | 'profile' | 'password' | 'delete';
    error: string;
}

export type AccountSection = 'username' | 'email' | 'profile' | 'password';

export interface SectionProps {
    open: boolean;
    onToggle: () => void;
    result: ActionResult | undefined;
}
