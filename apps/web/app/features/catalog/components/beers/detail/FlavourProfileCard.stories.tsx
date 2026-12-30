import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import FlavourProfileCard from './FlavourProfileCard';

const meta = {
    title: 'Beers/Detail/FlavourProfileCard',
    component: FlavourProfileCard,
    tags: ['autodocs'],
    args: { taste: { bitterness: 8, sweetness: 3, body: 4, roast: 0, acidity: 2 } },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: 'Taste meter with five values, each from 0 to 10.',
            },
        },
    },
} satisfies Meta<typeof FlavourProfileCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByRole('progressbar', { name: 'Bitterness 8 out of 10' }),
        ).toBeInTheDocument();
    },
};
