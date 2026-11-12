import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import Avatar from './Avatar';

const meta = {
    title: 'Beers/Avatar',
    component: Avatar,
    tags: ['autodocs'],
    args: { initials: 'DS' },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Initials avatar shared by ActivityCard, CommentItem and CommentsCard. Pass `colourIndex` to cycle through a palette for a list of different people; omit it for the fixed current-user colour.',
            },
        },
    },
} satisfies Meta<typeof Avatar>;

export default meta;
type Story = StoryObj<typeof meta>;

export const CurrentUser: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('DS')).toBeInTheDocument();
    },
};

export const CycledColour: Story = {
    args: { colourIndex: 2 },
};
