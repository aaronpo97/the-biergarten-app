import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import SrmSwatch from './SrmSwatch';

const meta = {
    title: 'Beers/SrmSwatch',
    component: SrmSwatch,
    tags: ['autodocs'],
    args: { srm: 7 },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Flat colour panel standing in for a beer photo, coloured by its SRM value. Colour is never the only cue - the label always carries the plain-language name and the number.',
            },
        },
    },
} satisfies Meta<typeof SrmSwatch>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Pale: Story = {
    args: { srm: 4 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('img', { name: /pale gold, 4 SRM/i })).toBeInTheDocument();
    },
};

export const Dark: Story = {
    args: { srm: 38 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('img', { name: /black, 38 SRM/i })).toBeInTheDocument();
    },
};

export const Large: Story = {
    args: { srm: 20, size: 'lg' },
};

export const ColourNotRecorded: Story = {
    args: { srm: null },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('img', { name: 'Colour not recorded' })).toBeInTheDocument();
    },
};
