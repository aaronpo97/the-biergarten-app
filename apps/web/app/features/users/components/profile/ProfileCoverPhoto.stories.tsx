import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, waitFor, within } from 'storybook/test';
import ProfileCoverPhoto from './ProfileCoverPhoto';

const profileCoverPhotoDescription = `Banner across the top of the public profile page. It renders the photo from the public profile payload's \`coverPhotoUrl\`, and shows a plain band when that field is empty or the image fails to load.`;

const meta = {
    title: 'Users/ProfileCoverPhoto',
    component: ProfileCoverPhoto,
    tags: ['autodocs'],
    args: {
        displayName: 'Maren Iverson',
        coverPhotoUrl: 'https://picsum.photos/id/1080/1200/380',
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: profileCoverPhotoDescription,
            },
        },
    },
} satisfies Meta<typeof ProfileCoverPhoto>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithPhoto: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        const image = canvas.getByRole('img', { name: "Maren Iverson's cover photo" });
        await expect(image).toHaveAttribute('src', 'https://picsum.photos/id/1080/1200/380');
    },
};

export const WithoutPhoto: Story = {
    args: { coverPhotoUrl: '' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.queryByRole('img')).not.toBeInTheDocument();
    },
};

export const BrokenPhotoUrl: Story = {
    args: { coverPhotoUrl: 'https://example.invalid/missing-cover.jpg' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await waitFor(() => expect(canvas.queryByRole('img')).not.toBeInTheDocument());
    },
};
