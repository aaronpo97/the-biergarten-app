import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import QuickFilterPills from './QuickFilterPills';
import type { PresetId } from './presets';

const meta = {
    title: 'Beers/QuickFilterPills',
    component: QuickFilterPills,
    tags: ['autodocs'],
    args: { activePresetIds: new Set<PresetId>(), onTogglePreset: fn() },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Independently-toggleable preset filters (Session, Hoppy, Dark and roasty, Sour and fruity, Strong) for the Beers index.',
            },
        },
    },
} satisfies Meta<typeof QuickFilterPills>;

export default meta;
type Story = StoryObj<typeof meta>;

export const NonePressed: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: 'Hoppy' }));
        await expect(args.onTogglePreset).toHaveBeenCalledWith('hoppy');
    },
};

export const SomePressed: Story = {
    args: { activePresetIds: new Set<PresetId>(['hoppy', 'strong']) },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('button', { name: 'Hoppy' })).toHaveAttribute(
            'aria-pressed',
            'true',
        );
    },
};
