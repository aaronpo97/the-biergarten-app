import type { Meta, StoryObj } from '@storybook/react-vite';
import { createMemoryRouter, RouterProvider, useLoaderData, useRouteError } from 'react-router';
import { expect, fn, within } from 'storybook/test';
import RouteErrorState from '../../components/ui/error/RouteErrorState';
import type { UserAccountDetails } from '../auth/auth.server';
import { loadAccountDetails } from './loadAccountDetails';

interface Props {
    fetchAccount: () => Promise<UserAccountDetails>;
}

const LoadedDetails = () => {
    const details = useLoaderData<typeof loadAccountDetails>();
    return <p>{Object.values(details).join(' | ')}</p>;
};

const LoadFailure = () => <RouteErrorState error={useRouteError()} />;

const Harness = ({ fetchAccount }: Props) => (
    <RouterProvider
        router={createMemoryRouter([
            {
                path: '/',
                loader: () => loadAccountDetails(fetchAccount),
                Component: LoadedDetails,
                ErrorBoundary: LoadFailure,
                HydrateFallback: () => null,
            },
        ])}
    />
);

const meta = {
    title: 'Account/LoadAccountDetails',
    component: Harness,
    parameters: { usesDataRouter: true },
} satisfies Meta<typeof Harness>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Loaded: Story = {
    args: {
        fetchAccount: async () => ({
            username: 'hops',
            firstName: 'Ada',
            lastName: 'Brewer',
            email: 'ada@example.com',
            dateOfBirth: '1990-04-12T00:00:00',
        }),
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            await canvas.findByText('Ada | Brewer | ada@example.com | 1990-04-12'),
        ).toBeInTheDocument();
    },
};

export const FetchFails: Story = {
    args: { fetchAccount: fn().mockRejectedValue(new TypeError('fetch failed')) },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(await canvas.findByText('Service unavailable')).toBeInTheDocument();
        await expect(canvas.getByText(/could not load your account details/i)).toBeInTheDocument();
        await expect(canvas.queryByText('fetch failed')).not.toBeInTheDocument();
    },
};
