import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import TrendingStrip, { type TrendingStripItem } from './TrendingStrip';

const items: TrendingStripItem[] = [
    {
        id: 'switchyard',
        name: 'Switchyard',
        brewery: 'Cascade Hollow Brewing',
        srm: 7,
        metricLabel: '48 check-ins this week',
    },
    {
        id: 'night-shift',
        name: 'Night Shift',
        brewery: 'Cassis & Coal',
        srm: 38,
        metricLabel: '61 check-ins this week',
    },
];

const meta = {
    title: 'Beers/TrendingStrip',
    component: TrendingStrip,
    tags: ['autodocs'],
    args: { items, mode: 'trending', onModeChange: fn() },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Featured-list strip on the Beers index, toggling between trending check-ins and newly added beers. Metrics are mock data pending real check-in tracking.',
            },
        },
    },
} satisfies Meta<typeof TrendingStrip>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Trending: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Trending this week')).toBeInTheDocument();
        await userEvent.click(canvas.getByRole('button', { name: 'Newly added' }));
        await expect(args.onModeChange).toHaveBeenCalledWith('newly-added');
    },
};

export const NewlyAdded: Story = {
    args: {
        mode: 'newly-added',
        items: items.map((item) => ({ ...item, metricLabel: 'Added 5 days ago' })),
    },
};
