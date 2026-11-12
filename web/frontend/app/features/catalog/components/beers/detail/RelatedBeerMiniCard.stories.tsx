import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import RelatedBeerMiniCard from './RelatedBeerMiniCard';

const meta = {
    title: 'Beers/Detail/RelatedBeerMiniCard',
    component: RelatedBeerMiniCard,
    tags: ['autodocs'],
    args: {
        beer: { id: 'yard-lamp', name: 'Yard Lamp', style: 'Czech Pale Lager', abv: 4.9, srm: 4 },
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Small link card used by RelatedBeersCard ("More from X" / "Similar beers").',
            },
        },
    },
} satisfies Meta<typeof RelatedBeerMiniCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Yard Lamp')).toBeInTheDocument();
        await expect(canvas.getByRole('link')).toHaveAttribute('href', '/beers/yard-lamp');
    },
};
