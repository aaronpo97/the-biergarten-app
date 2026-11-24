import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import RatingsCard from './RatingsCard';

const meta = {
    title: 'Beers/Detail/RatingsCard',
    component: RatingsCard,
    tags: ['autodocs'],
    args: { avgRating: 3.7, ratingCount: 96, histogram: [18, 41, 26, 8, 3] },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Average rating and star histogram. Lean beers carry only an average and count, with no per-star breakdown; a beer with zero ratings shows an empty state regardless of richness.',
            },
        },
    },
} satisfies Meta<typeof RatingsCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithHistogram: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('3.7')).toBeInTheDocument();
        await expect(canvas.getByText('96 ratings')).toBeInTheDocument();
    },
};

export const WithoutHistogram: Story = {
    args: { avgRating: 3.8, ratingCount: 64, histogram: undefined },
};

export const NoRatings: Story = {
    args: { avgRating: 0, ratingCount: 0, histogram: [0, 0, 0, 0, 0] },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/no ratings yet/i)).toBeInTheDocument();
    },
};
