import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import BreweryCard from './BreweryCard';
import type { Brewery, BreweryLocation } from '../../breweries.server';

const breweryCardDescription = `Numbered row of the brewery directory list. These stories cover a brewery with a full mapped location, one whose location has no coordinates (no "View on map" button), one with an empty street line, and one with no location at all.`;

const portlandLocation: BreweryLocation = {
    breweryPostLocationId: 'loc-1',
    breweryPostId: 'brewery-1',
    cityId: 'city-1',
    cityName: 'Portland',
    stateProvinceName: 'Oregon',
    stateProvinceCode: 'US-OR',
    countryName: 'United States',
    countryCode: 'US',
    addressLine1: '123 Hop Street',
    addressLine2: null,
    postalCode: '97201',
    coordinates: { latitude: 45.5152, longitude: -122.6784 },
};

const breweryWithLocation: Brewery = {
    breweryPostId: 'brewery-1',
    postedById: 'user-1',
    breweryName: 'Cascade Hollow Brewing',
    description:
        'A small-batch brewery known for hazy IPAs and barrel-aged sours, tucked into an old warehouse district.',
    createdAt: '2024-03-01T12:00:00.000Z',
    updatedAt: null,
    location: portlandLocation,
    averageRating: 4,
    ratingCount: 76,
    yourRating: null,
    beerCount: 14,
    featuredDates: [],
    foundedYear: 2014,
    breweryType: 'Microbrewery',
    website: 'https://brewery.example.com',
};

const breweryWithoutCoordinates: Brewery = {
    ...breweryWithLocation,
    breweryPostId: 'brewery-2',
    breweryName: 'Foggy Bottom Brewhouse',
    location: { ...portlandLocation, coordinates: null },
};

const breweryWithoutLocation: Brewery = {
    ...breweryWithLocation,
    breweryPostId: 'brewery-3',
    breweryName: 'Unmapped Ales',
    location: null,
};

const meta = {
    title: 'Breweries/BreweryCard',
    component: BreweryCard,
    tags: ['autodocs'],
    args: { number: 1, onShowOnMap: fn() },
    decorators: [
        (Story) => (
            <ol className="list-none p-0">
                <Story />
            </ol>
        ),
    ],
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: breweryCardDescription,
            },
        },
    },
} satisfies Meta<typeof BreweryCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithLocation: Story = {
    args: { brewery: breweryWithLocation },
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByRole('heading', { name: 'Cascade Hollow Brewing' }),
        ).toBeInTheDocument();
        await expect(canvas.getByText('Portland, Oregon')).toBeInTheDocument();
        await expect(
            canvas.getByText('123 Hop Street, Portland, Oregon 97201, United States'),
        ).toBeInTheDocument();
        await expect(canvasElement.textContent).not.toContain('US-OR');

        const nameLink = canvas.getByRole('link', { name: 'Cascade Hollow Brewing' });
        await expect(nameLink).toHaveAttribute('href', '/breweries/brewery-1');

        await userEvent.click(
            canvas.getByRole('button', { name: 'View Cascade Hollow Brewing on map' }),
        );
        await expect(args.onShowOnMap).toHaveBeenCalledWith('brewery-1');
    },
};

export const Selected: Story = {
    args: { brewery: breweryWithLocation, selected: true },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('listitem')).toHaveAttribute('aria-current', 'true');
    },
};

export const WithoutCoordinates: Story = {
    args: { brewery: breweryWithoutCoordinates },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Portland, Oregon')).toBeInTheDocument();
        await expect(canvas.queryByRole('button')).not.toBeInTheDocument();
    },
};

export const WithoutStreetAddress: Story = {
    args: {
        brewery: {
            ...breweryWithLocation,
            location: { ...portlandLocation, addressLine1: '' },
        },
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByText('Address unavailable, Portland, United States'),
        ).toBeInTheDocument();
    },
};

export const WithoutLocation: Story = {
    args: { brewery: breweryWithoutLocation },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Unmapped Ales' })).toBeInTheDocument();
        await expect(canvas.getByText('Address unavailable')).toBeInTheDocument();
        await expect(canvas.queryByRole('button')).not.toBeInTheDocument();
    },
};
