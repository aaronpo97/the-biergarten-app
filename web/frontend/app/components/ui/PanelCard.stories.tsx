import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import PanelCard from './PanelCard';

const meta = {
    title: 'UI/PanelCard',
    component: PanelCard,
    tags: ['autodocs'],
    args: {
        title: 'Comments',
        children: <p>Card body content goes here.</p>,
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Generic titled card wrapper, with an optional `aside` slot next to the title for counts. Shared across the beers and beer-styles detail pages.',
            },
        },
    },
} satisfies Meta<typeof PanelCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Comments' })).toBeInTheDocument();
    },
};

export const WithAside: Story = {
    args: { aside: '3' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('3')).toBeInTheDocument();
    },
};
