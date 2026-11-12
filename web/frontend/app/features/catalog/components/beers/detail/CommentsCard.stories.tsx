import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import CommentsCard from './CommentsCard';

const comments = [
    {
        id: 'c1',
        user: 'Dev Sharma',
        initials: 'DS',
        time: '2 days ago',
        text: 'Properly bitter without being harsh.',
    },
];

const meta = {
    title: 'Beers/Detail/CommentsCard',
    component: CommentsCard,
    tags: ['autodocs'],
    args: { comments, loggedIn: true, currentUserInitials: 'YO', onAddComment: fn() },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Comment list plus a post form. Signed-out visitors see a sign-in prompt instead of the form.',
            },
        },
    },
} satisfies Meta<typeof CommentsCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const LoggedIn: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        const textarea = canvas.getByPlaceholderText('What did you notice in the glass?');
        await userEvent.type(textarea, 'Great with fried chicken.');
        await userEvent.click(canvas.getByRole('button', { name: 'Post comment' }));
        await expect(args.onAddComment).toHaveBeenCalledWith('Great with fried chicken.');
    },
};

export const LoggedOut: Story = {
    args: { loggedIn: false },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/sign in to comment on beers/i)).toBeInTheDocument();
    },
};

export const NoComments: Story = {
    args: { comments: [] },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/no comments yet/i)).toBeInTheDocument();
    },
};
