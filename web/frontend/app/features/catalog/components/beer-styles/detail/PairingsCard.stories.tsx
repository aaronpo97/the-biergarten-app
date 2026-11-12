import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import PairingsCard from './PairingsCard';
import { FILLER_PAIRINGS, FILLER_SERVING_NOTE } from '../../../utils/filler-beer-styles';

const description = `Food pairings and a serving note. Both are lorem ipsum and identical for every style, because no reachable source backs per-style pairing or serving data; the schema has nowhere to put it either.`;

const meta = {
    title: 'Beer Styles/PairingsCard',
    component: PairingsCard,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof PairingsCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    args: { pairings: FILLER_PAIRINGS, servingNote: FILLER_SERVING_NOTE },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Pairs with')).toBeVisible();
        await expect(canvas.getByText('Lorem ipsum')).toBeVisible();
    },
};
