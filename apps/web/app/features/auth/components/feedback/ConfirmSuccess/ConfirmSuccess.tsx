import { Link } from 'react-router';
import LocalDate from '../../../../../components/ui/LocalDate';
import { authButtonClassName } from '../../forms/authButtonClassName';

interface ConfirmSuccessProps {
    confirmedDate: string;
}

const ConfirmSuccess = ({ confirmedDate }: ConfirmSuccessProps) => (
    <>
        <h1 className="-mb-1 text-form">Email confirmed!</h1>
        <p className="text-base-content/70">
            Your email address has been verified. <LocalDate value={confirmedDate} />
        </p>
        <Link to="/dashboard" className={authButtonClassName}>
            Go to dashboard
        </Link>
    </>
);

export default ConfirmSuccess;
