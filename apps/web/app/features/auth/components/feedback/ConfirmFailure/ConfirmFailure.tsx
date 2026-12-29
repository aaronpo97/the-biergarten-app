import { Link } from 'react-router';
import AuthErrorAlert from '../AuthErrorAlert/AuthErrorAlert';

interface ConfirmFailureProps {
    error: string;
}

const ConfirmFailure = ({ error }: ConfirmFailureProps) => (
    <>
        <div className="text-error text-6xl">✕</div>
        <h1 className="card-title text-form">Confirmation Failed</h1>
        <AuthErrorAlert message={error} className="w-full" />
        <p className="text-base-content/70 text-sm">
            The confirmation link may have expired (valid for 30 minutes) or already been used.
        </p>
        <div className="card-actions w-full pt-2 flex-col gap-2">
            <Link to="/dashboard" className="btn btn-primary w-full">
                Back to Dashboard
            </Link>
        </div>
    </>
);

export default ConfirmFailure;
