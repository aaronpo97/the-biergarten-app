import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import ClientOnlyMap from './ClientOnlyMap';

const clientOnlyMapDescription = `Defers rendering a Leaflet map until after the client mounts (Leaflet touches \`window\`/\`document\` and can't run during SSR), showing a skeleton placeholder in the meantime.`;

const meta = {
    title: 'Breweries/ClientOnlyMap',
    component: ClientOnlyMap,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: clientOnlyMapDescription,
            },
        },
    },
} satisfies Meta<typeof ClientOnlyMap>;

export default meta;
type Story = StoryObj<typeof meta>;

export const RendersAfterMount: Story = {
    args: {
        placeholderClassName: 'skeleton h-45 w-full rounded-field',
        render: () => <div data-testid="map-stand-in">Map goes here</div>,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Map goes here')).toBeInTheDocument();
    },
};
