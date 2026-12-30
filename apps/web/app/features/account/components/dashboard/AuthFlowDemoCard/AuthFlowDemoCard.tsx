const features = [
    {
        title: 'Login',
        text: 'POST to /api/auth/login with username & password',
    },
    {
        title: 'Register',
        text: 'POST to /api/auth/register with full user details',
    },
    {
        title: 'Session',
        text: 'JWT access & refresh tokens stored in an HTTP-only cookie',
    },
    {
        title: 'Protected Routes',
        text: 'This dashboard requires authentication via requireAuth()',
    },
    {
        title: 'Token Refresh',
        text: 'POST to /api/auth/refresh with the refresh token in an X-Refresh-Token header',
    },
    {
        title: 'Account Management',
        text: 'PATCH /api/auth/username, /email, /password, /profile, and DELETE /account — see Account Settings',
    },
];

const AuthFlowDemoCard = () => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-3 p-4">
            <h2 className="card-title text-lg leading-tight">Auth Flow Demo</h2>
            <p className="text-base text-base-content/70">
                This demo showcases the following authentication features:
            </p>
            <ul className="flex flex-col gap-3">
                {features.map(({ title, text }) => (
                    <li key={title} className="border-t border-base-300 pt-3">
                        <p className="text-sm font-bold">{title}</p>
                        <p className="mt-1 text-base text-base-content/70 wrap-anywhere">{text}</p>
                    </li>
                ))}
            </ul>
        </div>
    </div>
);

export default AuthFlowDemoCard;
