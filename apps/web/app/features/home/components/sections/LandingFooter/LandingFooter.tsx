import { Link } from 'react-router';

const footerLinks = [
    { to: '/breweries', label: 'Breweries' },
    { to: '/beers', label: 'Beers' },
    { to: '/theme', label: 'Theme guide' },
];

interface LandingFooterProps {
    isAuthenticated: boolean;
}

const linkClass = 'link link-primary inline-flex min-h-11 items-center text-sm font-medium';

const LandingFooter = ({ isAuthenticated }: LandingFooterProps) => (
    <div className="bg-base-100">
        <footer className="mx-auto flex max-w-7xl flex-wrap items-center justify-center gap-x-6 gap-y-1 px-5 py-8 text-center tablet:justify-between tablet:gap-y-6 tablet:max-lg:px-8">
            <p className="m-0 w-full font-bold tablet:w-auto">The Biergarten App</p>

            <nav aria-label="Footer" className="contents">
                {footerLinks.map((link) => (
                    <Link key={link.to} to={link.to} className={linkClass}>
                        {link.label}
                    </Link>
                ))}
                {isAuthenticated ? (
                    <Link to="/dashboard" className={linkClass}>
                        Dashboard
                    </Link>
                ) : (
                    <Link to="/login" className={linkClass}>
                        Sign in
                    </Link>
                )}
            </nav>

            <p className="m-0 mt-2 w-full border-t border-base-300 pt-4 text-sm text-[var(--color-muted)] tablet:mt-0 tablet:w-auto tablet:border-0 tablet:pt-0 tablet:text-base">
                Please drink responsibly.
            </p>
        </footer>
    </div>
);

export default LandingFooter;
