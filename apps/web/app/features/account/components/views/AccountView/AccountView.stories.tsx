import type { Meta, StoryObj } from '@storybook/react-vite';
import { useState, type ComponentProps } from 'react';
import { createMemoryRouter, redirect, RouterProvider } from 'react-router';
import { expect, userEvent, within } from 'storybook/test';
import AccountView from './AccountView';

const accountViewDescription = `The account page behind a memory router: a 760px column with the Profile section open and the other sections closed.`;

const AccountViewHarness = (props: ComponentProps<typeof AccountView>) => {
    const [router] = useState(() =>
        createMemoryRouter([
            {
                path: '/',
                element: <AccountView {...props} />,
                // Matches the route action, which redirects with the same message on each save.
                action: () => redirect('/?toast=Profile+updated+successfully.'),
            },
        ]),
    );

    return <RouterProvider router={router} />;
};

const meta = {
    title: 'Account/AccountView',
    component: AccountView,
    parameters: {
        layout: 'fullscreen',
        usesDataRouter: true,
        docs: {
            description: {
                component: accountViewDescription,
            },
        },
    },
    // Cancels the preview padding so the page has the viewport width.
    decorators: [
        (Story) => (
            <div className="-m-6 flex min-h-dvh flex-col">
                <Story />
            </div>
        ),
    ],
    args: {
        username: 'jane_doe',
        userAccountId: '0b6f5a3e-4c21-4a8e-9d7b-2f1e8c6a1d34',
        firstName: 'Jane',
        lastName: 'Doe',
        email: 'jane@example.com',
        dateOfBirth: '1990-05-14',
        result: undefined,
    },
    render: (args) => <AccountViewHarness {...args} />,
} satisfies Meta<typeof AccountView>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        const headings = canvas.getAllByRole('heading', { level: 2 });
        await expect(headings.map((heading) => heading.textContent)).toEqual([
            'Profile',
            'Username',
            'Email Address',
            'Password',
            'Delete Account',
        ]);
        await expect(canvas.getByLabelText('First Name')).toHaveValue('Jane');
        await expect(canvas.getAllByRole('button', { name: /^edit /i })).toHaveLength(3);
    },
};

export const EditSwapsTheOpenSection: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: 'Edit username' }));
        await expect(canvas.getByLabelText('New Username')).toHaveFocus();
        await expect(canvas.queryByLabelText('First Name')).not.toBeInTheDocument();
        await expect(canvas.getByRole('button', { name: 'Edit profile' })).toBeInTheDocument();
    },
};

export const ClosesAfterEachSave: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        const save = async () => {
            await userEvent.click(canvas.getByRole('button', { name: 'Save profile' }));
            await expect(
                await canvas.findByRole('button', { name: 'Edit profile' }),
            ).toBeInTheDocument();
        };

        await save();
        await userEvent.click(canvas.getByRole('button', { name: 'Edit profile' }));
        await save();
    },
};
