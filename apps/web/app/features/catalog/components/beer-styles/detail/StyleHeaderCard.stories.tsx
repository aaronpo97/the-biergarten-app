import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import StyleHeaderCard from './StyleHeaderCard';
import { styleBySlug } from '../../../utils/style-lookup';

const description = `Opens the detail page with the colour scale, then the name, family and description. The listings line is omitted for a style nothing is listed under, so the page never claims "0 beers".`;

const americanIpa = styleBySlug('american-ipa')!;
const lichtenhainer = styleBySlug('lichtenhainer')!;

const meta = {
    title: 'Beer Styles/StyleHeaderCard',
    component: StyleHeaderCard,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleHeaderCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithListings: Story = {
    args: { style: americanIpa, beerCount: 387 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'American IPA' })).toBeVisible();
        await expect(canvas.getByText(/387 beers on the site/i)).toBeVisible();
        await expect(
            canvas.getByRole('link', { name: /read the history on wikipedia/i }),
        ).toHaveAttribute('href', americanIpa.wikipediaLink);
        await expect(canvas.getByText(americanIpa.description)).toBeVisible();
    },
};

export const WithoutListings: Story = {
    args: { style: lichtenhainer },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.queryByText(/beers on the site/i)).not.toBeInTheDocument();
    },
};
