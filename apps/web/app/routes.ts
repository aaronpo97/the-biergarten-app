import { type RouteConfig, index, route } from '@react-router/dev/routes';

export default [
    index('features/home/routes/home.tsx'),
    route('theme', 'features/theme/routes/theme.tsx'),
    route('login', 'features/auth/routes/login.tsx'),
    route('register', 'features/auth/routes/register.tsx'),
    route('logout', 'features/auth/routes/logout.tsx'),
    route('dashboard', 'features/account/routes/dashboard.tsx'),
    route('account', 'features/account/routes/account.tsx'),
    route('confirm', 'features/auth/routes/confirm.tsx'),
    route('beers', 'features/catalog/routes/beers.tsx'),
    route('beers/new', 'features/catalog/routes/beer-new.tsx'),
    route('beers/:id', 'features/catalog/routes/beer-detail.tsx'),
    route('beers/:id/edit', 'features/catalog/routes/beer-edit.tsx'),
    route('breweries', 'features/breweries/routes/breweries.tsx'),
    route('breweries/directory', 'features/breweries/routes/brewery-directory.tsx'),
    route('breweries/nearby', 'features/breweries/routes/resources/breweries-nearby.ts'),
    route('breweries/:id', 'features/breweries/routes/brewery-detail.tsx'),
    route('beer-styles', 'features/catalog/routes/beer-styles.tsx'),
    route('beer-styles/:styleName', 'features/catalog/routes/beer-style-detail.tsx'),
    route('users/:id', 'features/users/routes/user-profile.tsx'),
] satisfies RouteConfig;
