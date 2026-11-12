import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import TastingNotesCard from './TastingNotesCard';

const meta = {
    title: 'Beers/Detail/TastingNotesCard',
    component: TastingNotesCard,
    tags: ['autodocs'],
    args: {
        aroma: ['Grapefruit', 'Pine resin', 'Orange peel'],
        flavour: ['Citrus pith', 'Biscuit', 'Dank'],
        finish: ['Dry', 'Lingering bitter'],
        ingredients: [
            { label: 'Malt', value: 'Pale 2-row, Munich, Carapils' },
            { label: 'Hops', value: 'Simcoe, Centennial, Citra' },
        ],
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Aroma/flavour/finish chips and an ingredients list. Richness-agnostic - an empty state shows when a beer has no notes yet.',
            },
        },
    },
} satisfies Meta<typeof TastingNotesCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithNotes: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Grapefruit')).toBeInTheDocument();
    },
};

export const Empty: Story = {
    args: { aroma: [], flavour: [], finish: [], ingredients: [] },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/no tasting notes yet/i)).toBeInTheDocument();
    },
};
