import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import CommentItem from './CommentItem';

const meta = {
    title: 'Beers/Detail/CommentItem',
    component: CommentItem,
    tags: ['autodocs'],
    args: {
        index: 0,
        comment: {
            id: 'c1',
            user: 'Dev Sharma',
            initials: 'DS',
            time: '2 days ago',
            text: 'Properly bitter without being harsh. Best on draught, the can is a touch softer.',
        },
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Single comment row. Unlike the breweries feature, beer comments have no per-comment like button - the design prototype never had one.',
            },
        },
    },
} satisfies Meta<typeof CommentItem>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Dev Sharma')).toBeInTheDocument();
        await expect(canvas.getByText(/properly bitter/i)).toBeInTheDocument();
    },
};
