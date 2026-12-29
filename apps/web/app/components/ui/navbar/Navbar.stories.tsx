import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, screen, userEvent, waitFor, within } from 'storybook/test';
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

const narrowAuth = { username: 'audit_tester', userAccountId: 'user-1' };

const expectHeaderFits = async (canvasElement: HTMLElement, width: number) => {
    // Guards against a runner that ignores the viewport parameter.
    await expect(window.innerWidth).toBe(width);
    const canvas = within(canvasElement);
    const brand = canvas.getByRole('link', { name: /the biergarten app/i });
    await expect(brand.scrollWidth).toBeLessThanOrEqual(brand.clientWidth);
    await expect(canvas.queryByRole('link', { name: /^dashboard$/i })).not.toBeInTheDocument();
    await expect(canvas.getByRole('button', { name: 'audit_tester' })).toBeVisible();
};

export const AuthenticatedNarrow: Story = {
    args: { auth: narrowAuth },
    // The design audit tested a 375 x 812 phone viewport.
    parameters: {
        viewport: {
            options: {
                phone375: { name: 'Phone 375', styles: { width: '375px', height: '812px' } },
            },
            defaultViewport: 'phone375',
        },
    },
    play: async ({ canvasElement }) => expectHeaderFits(canvasElement, 375),
};

export const AuthenticatedNarrowest: Story = {
    args: { auth: narrowAuth },
    parameters: {
        viewport: {
            defaultViewport: 'mobile1',
        },
    },
    play: async ({ canvasElement }) => expectHeaderFits(canvasElement, 320),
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
        await userEvent.click(canvas.getByRole('button', { name: /^menu$/i }));
        await expect(canvas.getByRole('link', { name: /beer styles/i })).toBeInTheDocument();
        await userEvent.keyboard('{Escape}');
        await waitFor(() =>
            expect(canvas.queryByRole('link', { name: /beer styles/i })).not.toBeInTheDocument(),
        );
    },
};

const widthStory = (width: number): Story => ({
    args: { auth: null },
    parameters: {
        viewport: {
            options: {
                [`w${width}`]: {
                    name: `${width}px`,
                    styles: { width: `${width}px`, height: '800px' },
                },
            },
            defaultViewport: `w${width}`,
        },
    },
    play: async ({ canvasElement }) => {
        await expect(window.innerWidth).toBe(width);
        const canvas = within(canvasElement);
        const menu = canvas.queryByRole('button', { name: /^menu$/i });
        // Inline links replace the menu button from 1024px.
        if (width >= 1024) await expect(menu).not.toBeInTheDocument();
        else await expect(menu).toBeVisible();
    },
});

export const Phone: Story = widthStory(390);
export const Tablet: Story = widthStory(834);
export const Desktop: Story = widthStory(1280);
