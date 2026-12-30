import { Link } from 'react-router';
import { authButtonClassName } from '../../forms/authButtonClassName';

interface ConfirmFailureProps {
    error: string;
}

const ConfirmFailure = ({ error }: ConfirmFailureProps) => (
    <>
        <h1 className="-mb-1 text-form">Confirmation failed</h1>
        <p role="alert" className="text-base-content/70">
            {error}
        </p>
        <Link to="/dashboard" className={authButtonClassName}>
            Go to dashboard
        </Link>
    </>
);

export default ConfirmFailure;
