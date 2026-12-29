import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import SidebarCard from './SidebarCard';

const sidebarCardDescription = `Card shell for the brewery detail page sections: a level 2 heading, an optional aside on the heading row, and arbitrary content.`;

const meta = {
    title: 'Breweries/SidebarCard',
    component: SidebarCard,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component: sidebarCardDescription,
            },
        },
    },
} satisfies Meta<typeof SidebarCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    args: {
        title: 'Details',
        children: <p className="text-sm m-0">Founded 2014</p>,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByRole('heading', { name: 'Details', level: 2 }),
        ).toBeInTheDocument();
        await expect(canvas.getByText('Founded 2014')).toBeInTheDocument();
    },
};

export const WithAside: Story = {
    args: {
        title: 'Comments',
        aside: <span>3</span>,
        children: <p className="text-sm m-0">First comment</p>,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Comments' })).toBeInTheDocument();
        await expect(canvas.getByText('3')).toBeInTheDocument();
    },
};
