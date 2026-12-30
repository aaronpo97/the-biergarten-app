import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import StyleBeersCard from './StyleBeersCard';
import { FILLER_STYLE_BEERS } from '../../../utils/filler-style-detail';

const description = `Beers on the site brewed to this style. The list is placeholder data: the API has no beers-by-style query yet (#377).`;

const meta = {
    title: 'Beer Styles/StyleBeersCard',
    component: StyleBeersCard,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleBeersCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    args: { beers: FILLER_STYLE_BEERS, styleName: 'American IPA' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByRole('heading', { name: 'American IPA on the site' }),
        ).toBeVisible();
        await expect(canvas.getByText('4 beers')).toBeVisible();
        await expect(canvas.getByRole('link', { name: 'Cascade Hollow Brewing' })).toHaveAttribute(
            'href',
            '/breweries/brewery-1',
        );
        await expect(canvas.getByRole('link', { name: 'Browse every beer' })).toHaveAttribute(
            'href',
            '/beers',
        );
    },
};
