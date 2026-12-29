import {
    data,
    isRouteErrorResponse,
    Links,
    Meta,
    Outlet,
    Scripts,
    ScrollRestoration,
    useRouteLoaderData,
} from 'react-router';

import type { Route } from './+types/root';
import './app.css';
import Navbar from './components/ui/navbar/Navbar';
import ToastProvider from './components/ui/toast/ToastProvider';
import {
    destroySession,
    getOptionalAuth,
    isAccountStillValid,
    setCookieHeaders,
} from './features/auth/auth.server';
import AiDisclosureDialog from './features/home/components/interactive/AiDisclosureDialog/AiDisclosureDialog';
import { defaultThemeName, parseThemeCookie } from './features/theme/themes';

export const links: Route.LinksFunction = () => [
    { rel: 'icon', href: '/favicon.ico', sizes: 'any' },
    { rel: 'icon', type: 'image/png', sizes: '32x32', href: '/favicon-32x32.png' },
    { rel: 'icon', type: 'image/png', sizes: '16x16', href: '/favicon-16x16.png' },
    { rel: 'apple-touch-icon', sizes: '180x180', href: '/apple-touch-icon.png' },
    { rel: 'manifest', href: '/site.webmanifest' },
    { rel: 'preconnect', href: 'https://fonts.googleapis.com' },
    {
        rel: 'preconnect',
        href: 'https://fonts.gstatic.com',
        crossOrigin: 'anonymous',
    },
    {
        rel: 'stylesheet',
        href: 'https://fonts.googleapis.com/css2?family=Bricolage+Grotesque:opsz,wght@12..96,400..800&family=Public+Sans:ital,wght@0,400..700;1,400..700&display=swap',
    },
];

export const loader = async ({ request }: Route.LoaderArgs) => {
    const theme = parseThemeCookie(request.headers.get('Cookie'));
    const { auth, session, setCookie } = await getOptionalAuth(request);

    if (auth && !(await isAccountStillValid(auth.accessToken))) {
        return data(
            { auth: null, theme },
            { headers: { 'Set-Cookie': await destroySession(session) } },
        );
    }

    const navbarAuth = auth ? { username: auth.username, userAccountId: auth.userAccountId } : null;

    return data({ auth: navbarAuth, theme }, setCookieHeaders(setCookie));
};

export const Layout = ({ children }: { children: React.ReactNode }) => {
    const theme = useRouteLoaderData<typeof loader>('root')?.theme ?? defaultThemeName;

    return (
        <html lang="en" data-theme={theme}>
            <head>
                <meta charSet="utf-8" />
                <meta name="viewport" content="width=device-width, initial-scale=1" />
                <Meta />
                <Links />
            </head>
            <body>
                {children}
                <ScrollRestoration />
                <Scripts />
            </body>
        </html>
    );
};

const App = ({ loaderData }: Route.ComponentProps) => {
    const { auth } = loaderData;
    return (
        <div className="flex min-h-dvh flex-col">
            <a
                href="#main"
                className="btn btn-primary sr-only focus:not-sr-only focus:px-3 focus:py-2 focus:fixed focus:top-2 focus:left-2 focus:z-70"
            >
                Skip to content
            </a>
            <Navbar auth={auth} />
            <ToastProvider />
            <AiDisclosureDialog />
            <div id="main" tabIndex={-1} className="flex flex-1 scroll-mt-16 flex-col outline-none">
                <Outlet />
            </div>
        </div>
    );
};

export default App;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => {
    let message = 'Oops!';
    let details = 'An unexpected error occurred.';
    let stack: string | undefined;

    if (isRouteErrorResponse(error)) {
        message = error.status === 404 ? '404' : 'Error';
        details =
            error.status === 404
                ? 'The requested page could not be found.'
                : error.statusText || details;
    } else if (import.meta.env.DEV && error && error instanceof Error) {
        details = error.message;
        stack = error.stack;
    }

    return (
        <main className="mx-auto max-w-7xl px-5 pt-6 sm:pt-10">
            <h1>{message}</h1>
            <p>{details}</p>
            {stack && (
                <pre className="w-full p-4 overflow-x-auto">
                    <code>{stack}</code>
                </pre>
            )}
        </main>
    );
};
