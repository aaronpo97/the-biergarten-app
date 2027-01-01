import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import BreweryDetailsCard from './BreweryDetailsCard';

const breweryDetailsCardDescription = `Sidebar "Details" card on the brewery detail page: founded year, brewery type, and beer count. A missing year or type omits its row.`;

const meta = {
    title: 'Breweries/BreweryDetailsCard',
    component: BreweryDetailsCard,
    tags: ['autodocs'],
    args: {
        foundedYear: 2014,
        type: 'Microbrewery',
        beerCount: 9,
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: breweryDetailsCardDescription,
            },
        },
    },
} satisfies Meta<typeof BreweryDetailsCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Founded')).toBeInTheDocument();
        await expect(canvas.getByText('2014')).toBeInTheDocument();
        await expect(canvas.getByText('Microbrewery')).toBeInTheDocument();
        await expect(canvas.getByText('9')).toBeInTheDocument();
    },
};

export const MissingValues: Story = {
    args: { foundedYear: null, type: null },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.queryByText('Founded')).not.toBeInTheDocument();
        await expect(canvas.queryByText('Type')).not.toBeInTheDocument();
        await expect(canvas.getByText('Beers listed')).toBeInTheDocument();
    },
};
