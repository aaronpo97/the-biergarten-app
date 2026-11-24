import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import TasteGlossary from './TasteGlossary';

const description = `Defines the words the matchmaker and the taste profiles use. Two of the five entries are marked "Not measured yet", which is the point of the section: a reader should be able to tell when a bar is missing because the data is missing rather than because the beer scores zero.`;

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
        await expect(canvas.getAllByText('Not measured yet')).toHaveLength(2);
    },
};
