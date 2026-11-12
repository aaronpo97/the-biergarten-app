import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import StyleFamilyBrowser from './StyleFamilyBrowser';
import { stylesByFamily } from '../../utils/style-lookup';

const description = `The whole catalogue as a plain index, grouped by family, for readers who already know what they want. The first family is open by default; the rest are collapsed native disclosures.`;

const meta = {
    title: 'Beer Styles/StyleFamilyBrowser',
    component: StyleFamilyBrowser,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleFamilyBrowser>;

export default meta;
type Story = StoryObj<typeof meta>;

export const EveryFamily: Story = {
    args: { families: stylesByFamily() },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Lagers')).toBeVisible();
        await expect(canvas.getByText('Sours & Wild Ales')).toBeVisible();
        // The first family opens by default, so one of its styles is reachable.
        await expect(canvas.getByRole('link', { name: /altbier/i })).toHaveAttribute(
            'href',
            '/beer-styles/altbier',
        );
    },
};
