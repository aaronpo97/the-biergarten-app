import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import SearchSortToolbar from './SearchSortToolbar';

const meta = {
    title: 'Beers/SearchSortToolbar',
    component: SearchSortToolbar,
    tags: ['autodocs'],
    args: {
        query: '',
        onQueryChange: fn(),
        sort: 'rated',
        onSortChange: fn(),
        resultCount: 16,
        totalCount: 16,
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: 'Search input, sort dropdown, and result count for the Beers index.',
            },
        },
    },
} satisfies Meta<typeof SearchSortToolbar>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.type(canvas.getByLabelText('Search beers'), 'IPA');
        await expect(args.onQueryChange).toHaveBeenCalled();
        await expect(canvas.getByText('16 of 16 beers')).toBeInTheDocument();
    },
};

export const Filtered: Story = {
    args: { query: 'IPA', resultCount: 4 },
};
