import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import RegionLeaderboard from './RegionLeaderboard';
import { FILLER_REGION_STATS } from '../../../utils/filler-style-stats';

const description = `Ranked styles for one region, with each row's bar scaled against the region's own leader. The subheading changes when the region came from the reader's location rather than from the picker, since "nearest region to you" is a weaker claim than naming a region outright.`;

const oregon =
    FILLER_REGION_STATS.find((region) => region.code === 'US-OR') ?? FILLER_REGION_STATS[0];

const meta = {
    title: 'Beer Styles/RegionLeaderboard',
    component: RegionLeaderboard,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof RegionLeaderboard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const FromLocation: Story = {
    args: { region: oregon, fromLocation: true },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/nearest region to you/i)).toBeVisible();
        await expect(
            canvas.getByRole('heading', { name: `${oregon.regionName}, ${oregon.countryName}` }),
        ).toBeVisible();
    },
};

export const FromPicker: Story = {
    args: { region: oregon, fromLocation: false },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.queryByText(/nearest region to you/i)).not.toBeInTheDocument();
    },
};
