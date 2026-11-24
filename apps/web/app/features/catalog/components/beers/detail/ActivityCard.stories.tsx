import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import ActivityCard from './ActivityCard';

const meta = {
    title: 'Beers/Detail/ActivityCard',
    component: ActivityCard,
    tags: ['autodocs'],
    args: {
        activity: [
            {
                id: 'a1',
                user: 'Dev Sharma',
                initials: 'DS',
                rating: 4.5,
                time: '2 days ago',
                format: 'Draught',
                venue: 'The Rusty Spoon',
            },
        ],
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Recent check-ins list. Richness-agnostic - an empty array is a legitimate "nobody has checked in yet" state.',
            },
        },
    },
} satisfies Meta<typeof ActivityCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithActivity: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Dev Sharma')).toBeInTheDocument();
    },
};

export const Empty: Story = {
    args: { activity: [] },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/nobody has checked this beer in yet/i)).toBeInTheDocument();
    },
};
