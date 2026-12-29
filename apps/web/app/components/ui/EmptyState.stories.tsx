import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import EmptyState from './EmptyState';

const meta = {
    title: 'Feedback/EmptyState',
    component: EmptyState,
    tags: ['autodocs'],
    args: { children: 'No comments yet. Start the conversation.' },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Card for a successful request with no results: one sentence, plus one action if the reader can fix the gap. A failed request shows an error state instead.',
            },
        },
    },
} satisfies Meta<typeof EmptyState>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByText('No comments yet. Start the conversation.'),
        ).toBeInTheDocument();
    },
};

export const WithAction: Story = {
    args: {
        children: 'No beers yet.',
        action: (
            <button type="button" className="btn btn-primary btn-sm">
                Add a beer
            </button>
        ),
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('button', { name: 'Add a beer' })).toBeInTheDocument();
    },
};
