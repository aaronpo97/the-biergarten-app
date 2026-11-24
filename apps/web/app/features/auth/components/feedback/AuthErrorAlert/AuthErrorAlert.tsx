interface AuthErrorAlertProps {
    message: string;
    /** Per-field messages to list beneath the summary. */
    details?: readonly string[];
    className?: string;
}

const AuthErrorAlert = ({ message, details, className }: AuthErrorAlertProps) => (
    <div
        role="alert"
        className={`alert alert-error alert-soft flex-col items-start ${className ?? ''}`.trim()}
    >
        <span>{message}</span>

        {details?.length ? (
            <ul className="list-inside list-disc text-sm">
                {details.map((detail) => (
                    <li key={detail}>{detail}</li>
                ))}
            </ul>
        ) : null}
    </div>
);

export default AuthErrorAlert;
