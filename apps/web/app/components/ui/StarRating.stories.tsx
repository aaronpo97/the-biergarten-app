import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import StarRating from './StarRating';

const starRatingDescription = `Dual-purpose star control built on daisyUI's \`rating\` component. Read-only (no \`onChange\`) when used for an average or a display rating; interactive otherwise. Shared across the beers and breweries features.`;

const meta = {
    title: 'UI/StarRating',
    component: StarRating,
    tags: ['autodocs'],
    parameters: {
        layout: 'centered',
        docs: {
            description: {
                component: starRatingDescription,
            },
        },
    },
} satisfies Meta<typeof StarRating>;

export default meta;
type Story = StoryObj<typeof meta>;

export const ReadOnly: Story = {
    args: { value: 4, size: 'sm' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.queryByRole('radio')).not.toBeInTheDocument();
        await expect(canvas.getByRole('img', { name: '4 out of 5 stars' })).toBeInTheDocument();
    },
};

export const ReadOnlyFractional: Story = {
    args: { value: 4.1, size: 'md' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        const rating = canvas.getByRole('img', { name: '4.1 out of 5 stars' });
        const fills = Array.from(rating.children).map((star) => star.getAttribute('data-fill'));
        await expect(fills).toEqual(['100', '100', '100', '100', '10']);
        for (const star of Array.from(rating.children)) {
            await expect(star).toHaveAttribute('aria-hidden', 'true');
        }
    },
};

export const Interactive: Story = {
    args: { value: 0, size: 'lg', onChange: fn() },
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('radio', { name: 'Rate 3 of 5' }));
        await expect(args.onChange).toHaveBeenCalledWith(3);
    },
};
