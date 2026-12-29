import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import LoadMoreButton from './LoadMoreButton';

const meta = {
    title: 'Beers/LoadMoreButton',
    component: LoadMoreButton,
    tags: ['autodocs'],
    args: { loading: false, onLoadMore: fn() },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: 'Loads the next page of beers below the Beers index grid.',
            },
        },
    },
} satisfies Meta<typeof LoadMoreButton>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Ready: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.tab();
        await expect(canvas.getByRole('button', { name: 'Load more' })).toHaveFocus();
        await userEvent.keyboard('{Enter}');
        await expect(args.onLoadMore).toHaveBeenCalledOnce();
    },
};

export const Loading: Story = {
    args: { loading: true },
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        const button = canvas.getByRole('button', { name: 'Loading…' });
        await expect(button).toHaveAttribute('aria-disabled', 'true');
        button.focus();
        await userEvent.keyboard('{Enter}');
        await expect(args.onLoadMore).not.toHaveBeenCalled();
    },
};
