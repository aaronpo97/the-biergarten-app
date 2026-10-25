import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, screen, userEvent, within } from 'storybook/test';
import Navbar from './Navbar';

const navbarDescription = `Top-level navigation for the Biergarten website. These stories cover guest, authenticated, and mobile states so you can review branding, route visibility, account menu behavior, and responsive collapse without leaving Storybook.`;

const meta = {
    title: 'Navigation/Navbar',
    component: Navbar,
    tags: ['autodocs'],
    parameters: {
        layout: 'fullscreen',
        docs: {
            description: {
                component: navbarDescription,
            },
        },
    },
} satisfies Meta<typeof Navbar>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Guest: Story = {
    args: {
        auth: null,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('link', { name: /the biergarten app/i })).toBeInTheDocument();
        await expect(canvas.getByRole('link', { name: /sign in/i })).toBeInTheDocument();
        await expect(canvas.getByRole('link', { name: /create account/i })).toBeInTheDocument();
    },
};

export const Authenticated: Story = {
    args: {
        auth: {
            username: 'Hans',
            accessToken: 'access-token',
            refreshToken: 'refresh-token',
            userAccountId: 'user-1',
        },
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        const userButton = canvas.getByRole('button', { name: /hans/i });
        await expect(userButton).toBeInTheDocument();
        await userEvent.click(userButton);
        // MenuItems is anchor-positioned, which portals it outside canvasElement.
        await expect(screen.getByRole('menuitem', { name: /my profile/i })).toBeInTheDocument();
        await expect(screen.getByRole('menuitem', { name: /dashboard/i })).toBeInTheDocument();
        await expect(screen.getByRole('menuitem', { name: /logout/i })).toBeInTheDocument();
    },
};

export const MobileMenu: Story = {
    args: {
        auth: null,
    },
    parameters: {
        viewport: {
            defaultViewport: 'mobile1',
        },
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: /toggle navigation/i }));
        await expect(canvas.getByRole('link', { name: /beer styles/i })).toBeInTheDocument();
    },
};
