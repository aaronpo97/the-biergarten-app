import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import { sampleBrewery } from '../sampleBrewery';
import type { BreweryWithDistance } from '../types';
import NearbyBreweriesHeader from './NearbyBreweriesHeader';

const nearbyBreweriesHeaderDescription = `Heading row above the nearby-breweries list and map, showing the result count and search radius once a centre is known, or a loading message while location is still being resolved.`;

const withDistance: BreweryWithDistance[] = [
    { brewery: sampleBrewery, distanceMetres: 4200 },
    {
        brewery: { ...sampleBrewery, breweryPostId: 'brewery-mid', breweryName: 'Midrange Malts' },
        distanceMetres: 76000,
    },
];

const meta = {
    title: 'Breweries/NearbyBreweriesHeader',
    component: NearbyBreweriesHeader,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: nearbyBreweriesHeaderDescription,
            },
        },
    },
    args: {
        center: [45.52, -122.68],
        withDistance,
        radiusKm: 100,
        unit: 'km',
        centerLabel: 'your location',
    },
} satisfies Meta<typeof NearbyBreweriesHeader>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithResults: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('2 within 100 km of your location')).toBeInTheDocument();
    },
};

export const Loading: Story = {
    args: { center: null, withDistance: [] },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Finding breweries near you…')).toBeInTheDocument();
    },
};
