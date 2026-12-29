import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fireEvent, fn, userEvent, within } from 'storybook/test';
import FiltersPanel from './FiltersPanel';

const meta = {
    title: 'Beers/FiltersPanel',
    component: FiltersPanel,
    tags: ['autodocs'],
    args: {
        families: ['India Pale Ale', 'Stout', 'Pale Lager', 'Sour'],
        activeFamilies: new Set<string>(),
        onToggleFamily: fn(),
        breweries: ['Cascade Hollow Brewing', 'Cassis & Coal'],
        brewery: '',
        onBreweryChange: fn(),
        abv: [0, 12],
        abvBounds: [0, 12],
        onAbvChange: fn(),
        ibu: [0, 120],
        ibuBounds: [0, 120],
        onIbuChange: fn(),
        srm: [1, 40],
        srmBounds: [1, 40],
        onSrmChange: fn(),
        onClear: fn(),
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Sidebar filter panel on the Beers index: style family chips, a brewery select, and ABV/IBU/SRM range sliders.',
            },
        },
    },
} satisfies Meta<typeof FiltersPanel>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        const minimum = canvas.getByRole('slider', { name: 'Alcohol by volume, minimum' });
        await expect(minimum).toHaveAttribute('aria-valuetext', '0%');
        fireEvent.change(minimum, { target: { value: '5' } });
        await expect(args.onAbvChange).toHaveBeenCalledWith([5, 12]);
        // A press at the left end of the Bitterness track moves its minimum thumb.
        const track = canvas.getByRole('slider', { name: 'Bitterness, minimum' }).parentElement!;
        const { left } = track.getBoundingClientRect();
        fireEvent.pointerDown(track, { clientX: left });
        await expect(args.onIbuChange).toHaveBeenCalledWith([0, 120]);
        await userEvent.click(canvas.getByRole('button', { name: 'Stout' }));
        await expect(args.onToggleFamily).toHaveBeenCalledWith('Stout');
        await userEvent.click(canvas.getByRole('button', { name: 'Clear all filters' }));
        await expect(args.onClear).toHaveBeenCalledOnce();
    },
};

export const WithActiveFilters: Story = {
    args: {
        activeFamilies: new Set(['Stout']),
        brewery: 'Cassis & Coal',
        abv: [6, 12],
    },
};
