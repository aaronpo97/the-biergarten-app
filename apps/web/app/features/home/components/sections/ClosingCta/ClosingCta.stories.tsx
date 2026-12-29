import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import ClosingCta from './ClosingCta';

const closingCtaDescription = `Landing page closing call to action: centred headline with the sign-up and sign-in pair.`;

const meta = {
    title: 'Home/ClosingCta',
    component: ClosingCta,
    tags: ['autodocs'],
    parameters: {
        layout: 'fullscreen',
        docs: {
            description: {
                component: closingCtaDescription,
            },
        },
    },
} satisfies Meta<typeof ClosingCta>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);

        await expect(
            canvas.getByRole('heading', { name: /your next favourite brewery is on the list/i }),
        ).toBeInTheDocument();
        await expect(canvas.getByRole('link', { name: 'Create an account' })).toHaveAttribute(
            'href',
            '/register',
        );
        await expect(canvas.getByRole('link', { name: 'Sign in' })).toHaveAttribute(
            'href',
            '/login',
        );
    },
};

// Joined buttons overlap by 1px, so the joined gap is -1.
const widthStory = (width: number, gap: number): Story => ({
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
        const canvas = within(canvasElement);
        await expect(window.innerWidth).toBe(width);

        const [first, second] = canvas.getAllByRole('link');
        await expect(
            Math.round(second.getBoundingClientRect().left - first.getBoundingClientRect().right),
        ).toBe(gap);
    },
});

export const Phone: Story = widthStory(599, -1);
export const Tablet: Story = widthStory(600, 12);
