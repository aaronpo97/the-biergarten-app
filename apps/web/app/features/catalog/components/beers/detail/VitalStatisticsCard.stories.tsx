import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import VitalStatisticsCard from './VitalStatisticsCard';
import { STYLE_PROFILES } from '../../../utils/filler-beers';

const meta = {
    title: 'Beers/Detail/VitalStatisticsCard',
    component: VitalStatisticsCard,
    tags: ['autodocs'],
    args: {
        abv: 6.8,
        ibu: 62,
        srm: 7,
        profile: STYLE_PROFILES['American IPA'],
        taste: { bitterness: 8, sweetness: 3, body: 4, roast: 0, acidity: 2 },
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'ABV/IBU range bars, an SRM colour-scale strip with the style range bracketed, and (when `taste` is given) a flavour-profile taste meter. Takes plain primitives and a BeerStyleProfile rather than a FillerBeer, so the route owns the richness-tier branching.',
            },
        },
    },
} satisfies Meta<typeof VitalStatisticsCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const FullBeer: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Flavour profile')).toBeInTheDocument();
    },
};

export const LeanBeer: Story = {
    args: {
        abv: 4.2,
        ibu: 18,
        srm: 4,
        profile: STYLE_PROFILES['Blonde Ale'],
        taste: undefined,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.queryByText('Flavour profile')).not.toBeInTheDocument();
    },
};
