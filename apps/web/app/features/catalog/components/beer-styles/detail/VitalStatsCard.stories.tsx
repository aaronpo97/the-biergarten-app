import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import VitalStatsCard from './VitalStatsCard';
import { styleBySlug } from '../../../utils/style-lookup';

const description = `Strength, bitterness and colour as bars, plus sweetness, which nothing in the catalogue measures and which therefore renders as an empty track with "Not measured yet" and no progress value. Styles whose colour range was estimated from their family say so.`;

const americanIpa = styleBySlug('american-ipa')!;
const altbier = styleBySlug('altbier')!;

const meta = {
    title: 'Beer Styles/VitalStatsCard',
    component: VitalStatsCard,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof VitalStatsCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const SourcedColour: Story = {
    args: { style: americanIpa },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Not measured yet')).toBeVisible();
        await expect(canvas.getByText('40–70 IBU')).toBeVisible();
        await expect(canvas.queryByText(/colour range is an estimate/i)).not.toBeInTheDocument();
    },
};

export const EstimatedColour: Story = {
    args: { style: altbier },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/colour range is an estimate/i)).toBeVisible();
    },
};
