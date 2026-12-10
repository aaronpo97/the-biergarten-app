import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import BeerListCard from './BeerListCard';
import { FILLER_BEERS } from '../../utils/filler-brewery-detail';

const beerListCardDescription = `A brewery's beer list on the detail page: name and description, style badge, ABV and star rating for each row. Each name links to the beer page. The route gets the beers from \`GET /api/brewery/{id}/beers\`; the ratings are filler until the API has beer ratings (BEER_HANDOFF.md). Signed-in visitors also see an "Add a beer" link.`;

const meta = {
    title: 'Breweries/BeerListCard',
    component: BeerListCard,
    tags: ['autodocs'],
    args: {
        beers: FILLER_BEERS,
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: beerListCardDescription,
            },
        },
    },
} satisfies Meta<typeof BeerListCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Beers (9)' })).toBeInTheDocument();
        await expect(canvas.getByRole('link', { name: /view all beers/i })).toHaveAttribute(
            'href',
            '/beers',
        );
        await expect(canvas.getByText('Switchyard IPA')).toBeInTheDocument();
        await expect(canvas.getByText('6.8% ABV')).toBeInTheDocument();
    },
};

export const SingleBeer: Story = {
    args: { beers: FILLER_BEERS.slice(0, 1) },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Beers (1)' })).toBeInTheDocument();
    },
};

export const SignedInCanAddBeer: Story = {
    args: { addBeerHref: '/beers/new?breweryId=cascade-hollow' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('link', { name: 'Add a beer' })).toHaveAttribute(
            'href',
            '/beers/new?breweryId=cascade-hollow',
        );
        await expect(canvas.getByRole('link', { name: 'Switchyard IPA' })).toHaveAttribute(
            'href',
            '/beers/1',
        );
    },
};

export const NoBeersYet: Story = {
    args: { beers: [], addBeerHref: '/beers/new?breweryId=cascade-hollow' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Beers (0)' })).toBeInTheDocument();
        await expect(canvas.getByText('No beers listed yet.')).toBeInTheDocument();
    },
};

export const NotYetRated: Story = {
    args: { beers: FILLER_BEERS.slice(0, 2).map((beer) => ({ ...beer, rating: null })) },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getAllByText('Not yet rated')).toHaveLength(2);
    },
};
