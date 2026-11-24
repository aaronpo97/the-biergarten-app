import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import EmptyState from './EmptyState';

const meta = {
    title: 'Beers/EmptyState',
    component: EmptyState,
    tags: ['autodocs'],
    args: { children: 'No comments yet. Start the conversation.' },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Dashed-border placeholder shared by every card with a legitimate empty state (comments, activity, tasting notes, ratings, venues).',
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
