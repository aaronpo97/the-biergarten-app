import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import RelatedBeersCard from './RelatedBeersCard';

const meta = {
    title: 'Beers/Detail/RelatedBeersCard',
    component: RelatedBeersCard,
    tags: ['autodocs'],
    args: {
        title: 'More from Cascade Hollow Brewing',
        beers: [
            { id: 'yard-lamp', name: 'Yard Lamp', style: 'Czech Pale Lager', abv: 4.9, srm: 4 },
            { id: 'hollow-light', name: 'Hollow Light', style: 'Blonde Ale', abv: 4.2, srm: 4 },
            { id: 'spur-line', name: 'Spur Line', style: 'Hazy IPA', abv: 6.2, srm: 5 },
        ],
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Row of RelatedBeerMiniCards, rendered twice on full beers ("More from the brewery", "Similar beers").',
            },
        },
    },
} satisfies Meta<typeof RelatedBeersCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByRole('heading', { name: 'More from Cascade Hollow Brewing' }),
        ).toBeInTheDocument();
        await expect(canvas.getByText('Spur Line')).toBeInTheDocument();
    },
};

export const SimilarBeers: Story = {
    args: {
        title: 'Similar beers',
        beers: [
            { id: 'night-shift', name: 'Night Shift', style: 'Imperial Stout', abv: 9.2, srm: 38 },
            { id: 'cold-frame', name: 'Cold Frame', style: 'American IPA', abv: 6.5, srm: 8 },
            { id: 'fog-bank', name: 'Fog Bank', style: 'Hazy IPA', abv: 6.7, srm: null },
        ],
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Similar beers' })).toBeInTheDocument();
        await expect(canvas.getByRole('link', { name: /fog bank/i })).toHaveAttribute(
            'href',
            '/beers/fog-bank',
        );
    },
};
