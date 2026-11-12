import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import StarRating from './StarRating';

const meta = {
    title: 'Beers/StarRating',
    component: StarRating,
    tags: ['autodocs'],
    args: { value: 3 },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Star rating used across the Beers feature. Read-only when `onChange` is omitted, interactive otherwise.',
            },
        },
    },
} satisfies Meta<typeof StarRating>;

export default meta;
type Story = StoryObj<typeof meta>;

export const ReadOnly: Story = {
    args: { value: 4 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByLabelText('4 out of 5 stars')).toBeInTheDocument();
    },
};

export const Interactive: Story = {
    args: { value: 0, onChange: fn() },
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByLabelText('Rate 4 of 5'));
        await expect(args.onChange).toHaveBeenCalledWith(4);
    },
};
