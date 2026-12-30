import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import VitalStatisticsCard from './VitalStatisticsCard';
import type { BeerStyleProfile } from '../types';

// Story fixtures: example style ranges, not real data.
const AMERICAN_IPA: BeerStyleProfile = {
    family: 'India Pale Ale',
    abvRange: [5.5, 7.5],
    ibuRange: [40, 70],
    srmRange: [6, 14],
};
const BLONDE_ALE: BeerStyleProfile = {
    family: 'Pale Ale',
    abvRange: [3.8, 5.5],
    ibuRange: [15, 28],
    srmRange: [5, 10],
};

const meta = {
    title: 'Beers/Detail/VitalStatisticsCard',
    component: VitalStatisticsCard,
    tags: ['autodocs'],
    args: {
        abv: 6.8,
        ibu: 62,
        srm: 7,
        profile: AMERICAN_IPA,
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'ABV/IBU range bars that say if each value is below, within or above the style range, and an SRM colour-scale strip with the style range bracketed. Takes plain primitives and an optional BeerStyleProfile; without a profile, or without an SRM, it shows the value bars alone.',
            },
        },
    },
} satisfies Meta<typeof VitalStatisticsCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const FullBeer: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getAllByText(/Within range\./)).toHaveLength(2);
        await expect(canvas.getByText('Colour')).toBeInTheDocument();
    },
};

export const OutsideRange: Story = {
    args: { abv: 3.5, ibu: 90 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/Below range\./)).toBeInTheDocument();
        await expect(canvas.getByText(/Above range\./)).toBeInTheDocument();
    },
};

export const LeanBeer: Story = {
    args: {
        abv: 4.2,
        ibu: 18,
        srm: 4,
        profile: BLONDE_ALE,
    },
};

export const NoStyleRanges: Story = {
    args: { abv: 5.2, ibu: 30, srm: null, profile: undefined },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getAllByText('No typical range is recorded for this style yet.'),
        ).toHaveLength(2);
        await expect(canvas.queryByText('Colour')).not.toBeInTheDocument();
    },
};
