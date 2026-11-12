import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import RelatedStylesCard from './RelatedStylesCard';
import { relatedStyles, styleBySlug } from '../../../utils/style-lookup';

const description = `Other styles in the same family, closest in strength first. A family with only one member shows a plain sentence rather than an empty list.`;

const americanIpa = styleBySlug('american-ipa')!;

const meta = {
    title: 'Beer Styles/RelatedStylesCard',
    component: RelatedStylesCard,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof RelatedStylesCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    args: { styles: relatedStyles(americanIpa), family: americanIpa.family },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'If you like this' })).toBeVisible();
        await expect(canvas.getByText('Pale Ales & IPAs')).toBeVisible();
    },
};

export const NoRelatives: Story = {
    args: { styles: [], family: 'Strong & Specialty' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/nothing else in the catalogue/i)).toBeVisible();
    },
};
