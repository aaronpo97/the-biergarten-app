import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import StyleBreweriesCard from './StyleBreweriesCard';
import { FILLER_STYLE_BREWERIES } from '../../../utils/filler-style-detail';

const description = `Breweries ranked by how many beers they list in this style. Placeholder data, blocked on the same missing beers-by-style query as the beer list.`;

const meta = {
    title: 'Beer Styles/StyleBreweriesCard',
    component: StyleBreweriesCard,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleBreweriesCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    args: { breweries: FILLER_STYLE_BREWERIES, styleName: 'American IPA' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Breweries known for it' })).toBeVisible();
        await expect(canvas.getByText('Most American IPA first')).toBeVisible();
        await expect(canvas.getByText('Burlington, VT')).toBeVisible();
    },
};
