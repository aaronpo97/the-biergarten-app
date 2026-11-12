import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, userEvent, within } from 'storybook/test';
import { fn } from 'storybook/test';
import StyleMatchmaker from './StyleMatchmaker';

const description = `Three picks that narrow the style grid. Each axis states the figure behind it, so "malty" and "strong" mean something specific, and the live match count warns about a dead end before the reader scrolls to an empty grid.`;

const meta = {
    title: 'Beer Styles/StyleMatchmaker',
    component: StyleMatchmaker,
    tags: ['autodocs'],
    args: { onChange: fn() },
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleMatchmaker>;

export default meta;
type Story = StoryObj<typeof meta>;

export const NothingPicked: Story = {
    args: {
        choice: { colour: 'any', bitterness: 'any', strength: 'any' },
        matchCount: 100,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('100 styles match')).toBeVisible();
        await expect(canvas.getByText('Under 25 IBU')).toBeVisible();
    },
};

export const Picked: Story = {
    args: {
        choice: { colour: 'dark', bitterness: 'hoppy', strength: 'strong' },
        matchCount: 3,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('button', { name: /brown to black/i })).toHaveAttribute(
            'aria-pressed',
            'true',
        );
        await expect(canvas.getByText('3 styles match')).toBeVisible();
    },
};

export const NoMatches: Story = {
    args: {
        choice: { colour: 'dark', bitterness: 'hoppy', strength: 'sessionable' },
        matchCount: 0,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Nothing matches all three picks')).toBeVisible();
    },
};

export const ChoosingReportsUpwards: Story = {
    args: {
        choice: { colour: 'any', bitterness: 'any', strength: 'any' },
        matchCount: 100,
    },
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: /straw to gold/i }));
        await expect(args.onChange).toHaveBeenCalledWith({
            colour: 'pale',
            bitterness: 'any',
            strength: 'any',
        });
    },
};
