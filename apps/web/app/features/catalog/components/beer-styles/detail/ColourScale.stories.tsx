import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import ColourScale from './ColourScale';

const description = `The full 1-40 SRM scale with one style's range bracketed on it, so a reader sees where the style sits among every other beer rather than just its own colour. The bracket is described in words for screen readers.`;

const meta = {
    title: 'Beer Styles/ColourScale',
    component: ColourScale,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof ColourScale>;

export default meta;
type Story = StoryObj<typeof meta>;

export const MidScale: Story = {
    args: { minSrm: 6, maxSrm: 14 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Deep amber')).toBeVisible();
        await expect(canvas.getByText('6–14 SRM')).toBeVisible();
        await expect(canvas.getByRole('img', { name: /covers 6 to 14 SRM/i })).toBeVisible();
    },
};

export const PaleEnd: Story = {
    args: { minSrm: 2, maxSrm: 4 },
};

export const DarkEnd: Story = {
    args: { minSrm: 30, maxSrm: 40 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Black')).toBeVisible();
    },
};

export const SingleValue: Story = {
    args: { minSrm: 20, maxSrm: 20 },
};
