import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import StyleLeaderboardRail from './StyleLeaderboardRail';
import { styleBySlug } from '../../utils/style-lookup';

const description = `Three popularity figures: most listed site-wide, most listed in the reader's region, and the style that gained the most places this month. The regional tile has three states, since it depends on a browser geolocation fix that can still be pending or refused.`;

const americanIpa = styleBySlug('american-ipa')!;
const americanAmberAle = styleBySlug('american-amber-ale')!;
const imperialStout = styleBySlug('imperial-stout')!;

const baseArgs = {
    mostListed: { style: americanIpa, beerCount: 387 },
    climber: { style: imperialStout, beerCount: 232, rankChange: 4 },
};

const meta = {
    title: 'Beer Styles/StyleLeaderboardRail',
    component: StyleLeaderboardRail,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleLeaderboardRail>;

export default meta;
type Story = StoryObj<typeof meta>;

export const RegionResolved: Story = {
    args: {
        ...baseArgs,
        regionPending: false,
        regional: { style: americanAmberAle, beerCount: 21, regionLabel: 'Oregon' },
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Most listed in Oregon')).toBeVisible();
        await expect(canvas.getByText('387 beers listed')).toBeVisible();
        await expect(canvas.getByText(/up 4 places/i)).toBeVisible();
    },
};

export const RegionPending: Story = {
    args: { ...baseArgs, regional: null, regionPending: true },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Finding your region')).toBeInTheDocument();
    },
};

export const RegionRefused: Story = {
    args: { ...baseArgs, regional: null, regionPending: false },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Region unknown')).toBeVisible();
        await expect(canvas.getByText(/share your location/i)).toBeVisible();
    },
};

export const ClimberFalling: Story = {
    args: {
        ...baseArgs,
        climber: { style: imperialStout, beerCount: 232, rankChange: -1 },
        regional: null,
        regionPending: false,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/down 1 place/i)).toBeVisible();
    },
};
