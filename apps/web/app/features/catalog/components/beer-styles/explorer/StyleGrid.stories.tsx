import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import StyleGrid, { PAGE_SIZE } from './StyleGrid';
import { FILLER_BEER_STYLES } from '../../../utils/filler-beer-styles';
import { FILLER_STYLE_TOTALS } from '../../../utils/filler-style-stats';

const description = `The results grid. Styles beyond the first page sit behind a "show more" button rather than loading on scroll, and an empty result is a dead end, so it suggests a way out instead of reporting zero.`;

const meta = {
    title: 'Beer Styles/StyleGrid',
    component: StyleGrid,
    tags: ['autodocs'],
    args: { onShowMore: fn(), onClearFilters: fn() },
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleGrid>;

export default meta;
type Story = StoryObj<typeof meta>;

export const FirstPage: Story = {
    args: {
        styles: FILLER_BEER_STYLES,
        totals: FILLER_STYLE_TOTALS,
        visibleCount: PAGE_SIZE,
    },
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('76 left')).toBeVisible();
        await userEvent.click(canvas.getByRole('button', { name: /show 24 more/i }));
        await expect(args.onShowMore).toHaveBeenCalled();
    },
};

export const LastPage: Story = {
    args: {
        styles: FILLER_BEER_STYLES.slice(0, 6),
        totals: FILLER_STYLE_TOTALS,
        visibleCount: PAGE_SIZE,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.queryByRole('button', { name: /show/i })).not.toBeInTheDocument();
    },
};

export const Empty: Story = {
    args: { styles: [], totals: {}, visibleCount: PAGE_SIZE },
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByText('Nothing fits all of those. Try removing a filter.'),
        ).toBeVisible();
        await userEvent.click(canvas.getByRole('button', { name: /start over/i }));
        await expect(args.onClearFilters).toHaveBeenCalled();
    },
};
