import { Disclosure, DisclosureButton, DisclosurePanel } from '@headlessui/react';
import { Link, useLocation } from 'react-router';
import NavLinks from './NavLinks';
import UserMenu from './UserMenu';

interface NavbarProps {
    auth: {
        username: string;
        userAccountId: string;
    } | null;
}

const Navbar = ({ auth }: NavbarProps) => {
    const { pathname } = useLocation();
    const onAuthRoute = pathname === '/login' || pathname === '/register';
    const showAuthActions = !auth && !onAuthRoute;

    return (
        <Disclosure
            as="nav"
            className="sticky top-0 z-50 border-b border-base-300 bg-base-100 shadow-md"
        >
            {({ open }) => (
                <>
                    <div className="navbar mx-auto max-w-7xl gap-1 px-2 sm:px-4">
                        <div className="navbar-start w-auto min-w-0 flex-1 gap-1 sm:gap-2">
                            <DisclosureButton
                                className="btn btn-ghost btn-square lg:hidden"
                                aria-label="Toggle navigation"
                            >
                                <svg
                                    xmlns="http://www.w3.org/2000/svg"
                                    fill="none"
                                    viewBox="0 0 24 24"
                                    className="h-5 w-5 stroke-current"
                                >
                                    {open ? (
                                        <path
                                            strokeLinecap="round"
                                            strokeLinejoin="round"
                                            strokeWidth="2"
                                            d="M6 18L18 6M6 6l12 12"
                                        />
                                    ) : (
                                        <path
                                            strokeLinecap="round"
                                            strokeLinejoin="round"
                                            strokeWidth="2"
                                            d="M4 6h16M4 12h16M4 18h16"
                                        />
                                    )}
                                </svg>
                            </DisclosureButton>

                            <Link
                                to="/"
                                className="inline-flex min-h-11 items-center truncate text-base font-bold sm:text-lg lg:text-xl"
                            >
                                The Biergarten App
                            </Link>
                        </div>

                        <NavLinks variant="desktop" showRegister={showAuthActions} />

                        <div className="navbar-end w-auto shrink-0 gap-2">
                            {showAuthActions && (
                                <Link
                                    to="/register"
                                    className="btn btn-ghost btn-sm hidden sm:inline-flex"
                                >
                                    Create account
                                </Link>
                            )}

                            {auth ? (
                                <>
                                    {/* Below sm the user menu carries Dashboard, so the app name has room. */}
                                    <Link
                                        to="/dashboard"
                                        className="btn btn-primary btn-sm hidden sm:inline-flex"
                                    >
                                        Dashboard
                                    </Link>

                                    <UserMenu
                                        username={auth.username}
                                        userAccountId={auth.userAccountId}
                                    />
                                </>
                            ) : (
                                !onAuthRoute && (
                                    <Link to="/login" className="btn btn-primary btn-sm">
                                        Sign in
                                    </Link>
                                )
                            )}
                        </div>
                    </div>

                    <DisclosurePanel className="border-t border-base-300 bg-base-100 px-4 py-3 shadow-lg lg:hidden">
                        <NavLinks variant="mobile" showRegister={showAuthActions} />
                    </DisclosurePanel>
                </>
            )}
        </Disclosure>
    );
};

export default Navbar;
