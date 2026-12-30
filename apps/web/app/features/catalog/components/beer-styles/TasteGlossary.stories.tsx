import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import TasteGlossary from './TasteGlossary';

const description = `How to read a style: the words the matchmaker and the taste profiles use, grouped into the three that come with numbers and the two a drinker judges by taste, so that a reader can tell when a figure is missing rather than zero.`;

const meta = {
    title: 'Beer Styles/TasteGlossary',
    component: TasteGlossary,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof TasteGlossary>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Malty or hoppy')).toBeVisible();
        await expect(canvas.getByRole('heading', { name: 'Compare by number' })).toBeVisible();
        await expect(canvas.getByRole('heading', { name: 'Judge by taste' })).toBeVisible();
    },
};
