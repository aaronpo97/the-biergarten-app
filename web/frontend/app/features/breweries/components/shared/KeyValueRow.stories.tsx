import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import KeyValueRow from './KeyValueRow';

const keyValueRowDescription = `Single label/value line used inside sidebar cards (Details, Community) on the brewery detail page — a label on the left, a bold value on the right.`;

const meta = {
    title: 'Breweries/KeyValueRow',
    component: KeyValueRow,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: keyValueRowDescription,
            },
        },
    },
} satisfies Meta<typeof KeyValueRow>;

export default meta;
type Story = StoryObj<typeof meta>;

export const StringValue: Story = {
    args: { label: 'Type', value: 'Microbrewery' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Type')).toBeInTheDocument();
        await expect(canvas.getByText('Microbrewery')).toBeInTheDocument();
    },
};

export const NumericValue: Story = {
    args: { label: 'Likes', value: 127 },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Likes')).toBeInTheDocument();
        await expect(canvas.getByText('127')).toBeInTheDocument();
    },
};
