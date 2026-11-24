import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import WhereToFindItCard from './WhereToFindItCard';

const meta = {
    title: 'Beers/Detail/WhereToFindItCard',
    component: WhereToFindItCard,
    tags: ['autodocs'],
    args: {
        venues: [
            { name: 'The Rusty Spoon', distance: '0.8 km', formats: ['On tap'] },
            { name: 'Northside Bottle Shop', distance: '3.1 km', formats: ['Cans'] },
        ],
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Venues reporting this beer in stock. Richness-agnostic - an empty array is a legitimate "no venues reported" state.',
            },
        },
    },
} satisfies Meta<typeof WhereToFindItCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithVenues: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('The Rusty Spoon')).toBeInTheDocument();
    },
};

export const Empty: Story = {
    args: { venues: [] },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByText(/no venues have reported stocking this beer/i),
        ).toBeInTheDocument();
    },
};
