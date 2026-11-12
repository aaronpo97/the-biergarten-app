import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import StyleFilters from './StyleFilters';

const description = `Search, family and sort controls for the style grid, with a chip for each active filter. Chips wrap rather than clipping, and clearing is available per chip; "Clear all" only appears once more than one filter is on.`;

const meta = {
    title: 'Beer Styles/StyleFilters',
    component: StyleFilters,
    tags: ['autodocs'],
    args: {
        onQueryChange: fn(),
        onFamilyChange: fn(),
        onSortChange: fn(),
        onClearAll: fn(),
    },
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleFilters>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Unfiltered: Story = {
    args: {
        query: '',
        family: 'all',
        sort: 'name',
        chips: [],
        resultCount: 100,
        totalCount: 100,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('100 of 100 styles')).toBeVisible();
        await expect(canvas.queryByRole('button', { name: /clear all/i })).not.toBeInTheDocument();
    },
};

export const Filtered: Story = {
    args: {
        query: 'smoked',
        family: 'Lagers',
        sort: 'listings',
        chips: [
            { id: 'query', label: '“smoked”', onClear: fn() },
            { id: 'family', label: 'Lagers', onClear: fn() },
        ],
        resultCount: 2,
        totalCount: 100,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('2 of 100 styles')).toBeVisible();
        await expect(canvas.getByRole('button', { name: /clear all/i })).toBeVisible();
    },
};

export const ClearingOneChip: Story = {
    args: {
        query: 'smoked',
        family: 'all',
        sort: 'name',
        chips: [{ id: 'query', label: '“smoked”', onClear: fn() }],
        resultCount: 2,
        totalCount: 100,
    },
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: /smoked/i }));
        await expect(args.chips[0].onClear).toHaveBeenCalled();
    },
};
