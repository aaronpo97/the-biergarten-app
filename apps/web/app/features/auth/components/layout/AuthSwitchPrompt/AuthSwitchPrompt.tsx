import { Link } from 'react-router';

interface AuthSwitchPromptProps {
    lead: string;
    to: string;
    label: string;
}

const AuthSwitchPrompt = ({ lead, to, label }: AuthSwitchPromptProps) => (
    <p className="flex flex-wrap items-center justify-center gap-2 text-center text-sm text-base-content/70">
        {lead}
        <Link
            to={to}
            className="link link-primary inline-flex min-h-7 pointer-coarse:min-h-10 items-center font-medium"
        >
            {label}
        </Link>
    </p>
);

export default AuthSwitchPrompt;
