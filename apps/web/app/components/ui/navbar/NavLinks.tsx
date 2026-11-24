import { DisclosureButton } from '@headlessui/react';
import { Link } from 'react-router';

const navLinks = [
    { to: '/theme', label: 'Theme' },
    { to: '/beers', label: 'Beers' },
    { to: '/breweries', label: 'Breweries' },
    { to: '/beer-styles', label: 'Beer Styles' },
];

interface NavLinksProps {
    variant: 'desktop' | 'mobile';
    showRegister: boolean;
}

const NavLinks = ({ variant, showRegister }: NavLinksProps) => {
    if (variant === 'desktop') {
        return (
            <div className="navbar-center hidden lg:flex gap-2">
                {navLinks.map((link) => (
                    <Link key={link.to} to={link.to} className="btn btn-ghost btn-sm">
                        {link.label}
                    </Link>
                ))}
            </div>
        );
    }

    return (
        <div className="flex flex-col gap-2">
            {navLinks.map((link) => (
                <DisclosureButton
                    key={link.to}
                    as={Link}
                    to={link.to}
                    className="btn btn-ghost justify-start text-base"
                >
                    {link.label}
                </DisclosureButton>
            ))}
            {showRegister && (
                <DisclosureButton
                    as={Link}
                    to="/register"
                    className="btn btn-ghost justify-start text-base"
                >
                    Create account
                </DisclosureButton>
            )}
        </div>
    );
};

export default NavLinks;
