import { Disclosure, DisclosurePanel } from '@headlessui/react';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import NavLinks from './NavLinks';

const navLinksDescription = `Primary navigation links used by the Navbar. The desktop variant is a horizontal row shown from the \`lg\` breakpoint up; the mobile variant is a vertical list that can also offer a registration link for guests.`;

const meta = {
    title: 'Navigation/NavLinks',
    component: NavLinks,
    tags: ['autodocs'],
    parameters: {
        layout: 'centered',
        docs: {
            description: {
                component: navLinksDescription,
            },
        },
    },
} satisfies Meta<typeof NavLinks>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Desktop: Story = {
    args: { variant: 'desktop', showRegister: false },
    parameters: { viewport: { defaultViewport: 'desktop' } },
};

export const MobileGuest: Story = {
    args: { variant: 'mobile', showRegister: true },
    decorators: [
        (Story) => (
            <Disclosure>
                <DisclosurePanel static>
                    <Story />
                </DisclosurePanel>
            </Disclosure>
        ),
    ],
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('link', { name: 'Breweries' })).toHaveAttribute(
            'href',
            '/breweries',
        );
        await expect(canvas.getByRole('link', { name: /create account/i })).toHaveAttribute(
            'href',
            '/register',
        );
    },
};

export const MobileAuthenticated: Story = {
    args: { variant: 'mobile', showRegister: false },
    decorators: [
        (Story) => (
            <Disclosure>
                <DisclosurePanel static>
                    <Story />
                </DisclosurePanel>
            </Disclosure>
        ),
    ],
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getAllByRole('link')).toHaveLength(4);
        await expect(
            canvas.queryByRole('link', { name: /create account/i }),
        ).not.toBeInTheDocument();
    },
};
