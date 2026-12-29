import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import BeerCard from './BeerCard';
import type { BeerListItem } from './types';

const beer: BeerListItem = {
    id: 'switchyard',
    name: 'Switchyard',
    brewery: 'Cascade Hollow Brewing',
    style: 'American IPA',
    family: 'India Pale Ale',
    abv: 6.8,
    ibu: 62,
    srm: 7,
    avgRating: 3.7,
    ratingCount: 96,
    addedDaysAgo: 41,
    weeklyCheckIns: 48,
};

const meta = {
    title: 'Beers/BeerCard',
    component: BeerCard,
    tags: ['autodocs'],
    args: { beer, wantToTry: false, onToggleWantToTry: fn() },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Grid card on the Beers index page. The whole card links to the beer detail page; the Save button stops propagation so it toggles independently.',
            },
        },
    },
} satisfies Meta<typeof BeerCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const NotSaved: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Switchyard' })).toBeInTheDocument();
        await userEvent.click(canvas.getByRole('button', { name: 'Save Switchyard' }));
        await expect(args.onToggleWantToTry).toHaveBeenCalledWith('switchyard');
    },
};

export const Saved: Story = {
    args: { wantToTry: true },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        const button = canvas.getByRole('button', { name: 'Save Switchyard' });
        await expect(button).toHaveAttribute('aria-pressed', 'true');
    },
};

export const NotYetRated: Story = {
    args: { beer: { ...beer, avgRating: 0, ratingCount: 0 } },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Not yet rated')).toBeInTheDocument();
    },
};

export const NoColourOrRating: Story = {
    args: { beer: { ...beer, family: undefined, srm: null, avgRating: null, ratingCount: 0 } },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Not yet rated')).toBeInTheDocument();
        await expect(canvas.getByRole('img', { name: 'Colour not recorded' })).toBeInTheDocument();
    },
};
