import type { Meta, StoryObj } from '@storybook/react-vite';
import { createMemoryRouter, RouterProvider } from 'react-router';
import { useState } from 'react';
import { expect, waitFor, within } from 'storybook/test';
import type { Brewery, BreweryLocation, SimplifiedBrewery } from '../../../breweries.server';
import FeaturedNearbyBreweries from './FeaturedNearbyBreweries';

const location: BreweryLocation = {
    breweryPostLocationId: 'loc-located',
    breweryPostId: 'brewery-located',
    cityId: 'city-1',
    cityName: 'Portland',
    stateProvinceName: 'Oregon',
    stateProvinceCode: 'US-OR',
    countryName: 'United States',
    countryCode: 'US',
    addressLine1: '123 Hop Street',
    addressLine2: null,
    postalCode: '97201',
    coordinates: { latitude: 45.52, longitude: -122.68 },
};

const locatedBrewery: SimplifiedBrewery = {
    breweryPostId: 'brewery-located',
    breweryName: 'Located Lagers',
    location,
    distanceMetres: 4800,
};

const featuredWithoutCoordinates: Brewery = {
    breweryPostId: 'brewery-featured',
    postedById: 'user-1',
    breweryName: 'Unmapped Ales',
    description: 'A brewery with no coordinates.',
    createdAt: '2026-01-01T00:00:00Z',
    updatedAt: null,
    location: { ...location, coordinates: null },
    averageRating: null,
    featuredDates: [],
    foundedYear: 2014,
    breweryType: 'Microbrewery',
    website: 'https://brewery.example.com',
    ratingCount: 0,
    yourRating: null,
    beerCount: 14,
};

const Harness = () => {
    const [router] = useState(() =>
        createMemoryRouter([
            {
                path: '/',
                element: (
                    <FeaturedNearbyBreweries
                        featured={featuredWithoutCoordinates}
                        locatedBrewery={locatedBrewery}
                        selectedId={null}
                        onSelect={() => undefined}
                    />
                ),
            },
            { path: '/breweries/nearby', loader: () => ({ breweries: [locatedBrewery] }) },
        ]),
    );

    return <RouterProvider router={router} />;
};

const meta = {
    title: 'Breweries/FeaturedNearbyBreweries',
    component: Harness,
    parameters: { layout: 'fullscreen', usesDataRouter: true },
} satisfies Meta<typeof Harness>;

export default meta;
type Story = StoryObj<typeof meta>;

export const FeaturedBreweryWithoutCoordinates: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await waitFor(() => expect(canvas.getByText('Located Lagers')).toBeInTheDocument(), {
            timeout: 3000,
        });
    },
};
