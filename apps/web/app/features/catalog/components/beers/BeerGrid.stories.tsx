import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import BeerGrid from './BeerGrid';
import type { BeerListItem } from './types';

const beers: BeerListItem[] = [
    {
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
    },
    {
        id: 'night-shift',
        name: 'Night Shift',
        brewery: 'Cassis & Coal',
        style: 'Imperial Stout',
        family: 'Stout',
        abv: 9.2,
        ibu: 55,
        srm: 38,
        avgRating: 4.0,
        ratingCount: 47,
        addedDaysAgo: 12,
        weeklyCheckIns: 61,
    },
];

const meta = {
    title: 'Beers/BeerGrid',
    component: BeerGrid,
    tags: ['autodocs'],
    args: { beers, wantToTryIds: new Set(), onToggleWantToTry: fn(), onClearFilters: fn() },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Responsive grid of BeerCards, or an empty state with a "Clear all filters" action when nothing matches.',
            },
        },
    },
} satisfies Meta<typeof BeerGrid>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithResults: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Switchyard' })).toBeInTheDocument();
        await expect(canvas.getByRole('heading', { name: 'Night Shift' })).toBeInTheDocument();
    },
};

export const Empty: Story = {
    args: { beers: [] },
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/no beers match these filters/i)).toBeInTheDocument();
        await userEvent.click(canvas.getByRole('button', { name: /clear all filters/i }));
        await expect(args.onClearFilters).toHaveBeenCalledOnce();
    },
};

export const EmptyWithMorePages: Story = {
    args: { beers: [], hasMore: true },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('No loaded beers match these filters.')).toBeInTheDocument();
    },
};

export const NoBeersYet: Story = {
    args: {
        beers: [],
        onClearFilters: undefined,
        emptyState: (
            <p className="m-0">
                <span className="font-bold">No beers yet.</span>
                <br />
                Beers that breweries add show here.
            </p>
        ),
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('No beers yet.')).toBeInTheDocument();
        await expect(canvas.queryByRole('button', { name: /clear all filters/i })).toBeNull();
    },
};
