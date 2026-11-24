import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import StyleSwatch from './StyleSwatch';

const description = `Colour chip for a style's SRM range. The chip is labelled with the colour name and the range, so the colour is never the only cue, and it carries a ring so a pale-straw swatch stays visible on the light themes.`;

const meta = {
    title: 'Beer Styles/StyleSwatch',
    component: StyleSwatch,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleSwatch>;

export default meta;
type Story = StoryObj<typeof meta>;

export const PaleStraw: Story = {
    args: { minSrm: 2, maxSrm: 4 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('img', { name: /pale gold, 2 to 4 SRM/i })).toBeVisible();
    },
};

export const DeepAmber: Story = {
    args: { minSrm: 6, maxSrm: 14 },
};

export const Black: Story = {
    args: { minSrm: 25, maxSrm: 40, size: 'lg' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('img', { name: /black, 25 to 40 SRM/i })).toBeVisible();
    },
};
