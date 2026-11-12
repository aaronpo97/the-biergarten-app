import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import BeerStyleCard from './BeerStyleCard';
import { styleBySlug } from '../../utils/style-lookup';

const description = `Grid card for one beer style. The left rail is the style's SRM colour range, so a grid of these reads as a colour chart; the family and colour name repeat it in words. The listings badge is omitted for styles nothing is listed under.`;

const americanIpa = styleBySlug('american-ipa')!;
const irishDryStout = styleBySlug('irish-dry-stout')!;
const grodziskie = styleBySlug('grodziskie')!;

const meta = {
    title: 'Beer Styles/BeerStyleCard',
    component: BeerStyleCard,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof BeerStyleCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithListings: Story = {
    args: { style: americanIpa, beerCount: 387 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'American IPA' })).toBeVisible();
        await expect(canvas.getByText('387 listed')).toBeVisible();
        await expect(canvas.getByText('5.5–7.5% ABV')).toBeVisible();
        await expect(canvas.getByRole('link', { name: /american ipa/i })).toHaveAttribute(
            'href',
            '/beer-styles/american-ipa',
        );
    },
};

export const Dark: Story = {
    args: { style: irishDryStout, beerCount: 205 },
};

export const WithoutListings: Story = {
    args: { style: grodziskie },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.queryByText(/listed$/)).not.toBeInTheDocument();
    },
};
