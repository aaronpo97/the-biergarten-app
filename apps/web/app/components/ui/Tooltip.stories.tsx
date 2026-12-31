import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, userEvent, waitFor, within } from 'storybook/test';
import Tooltip from './Tooltip';

const meta = {
    title: 'UI/Tooltip',
    component: Tooltip,
    tags: ['autodocs'],
    args: { text: 'Save', children: <button className="btn btn-sm">Hover me</button> },
    parameters: {
        layout: 'centered',
        docs: {
            description: {
                component: 'Shows a short text hint when the child is hovered or focused.',
            },
        },
    },
} satisfies Meta<typeof Tooltip>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Top: Story = {
    play: async ({ canvasElement }) => {
        const button = within(canvasElement).getByRole('button', { name: 'Hover me' });
        await expect(button.parentElement).toHaveAttribute('data-tip', 'Save');
    },
};

export const DismissedWithEscape: Story = {
    play: async ({ canvasElement }) => {
        const button = within(canvasElement).getByRole('button', { name: 'Hover me' });
        const wrapper = button.parentElement;
        await userEvent.hover(button);
        await userEvent.keyboard('{Escape}');
        await waitFor(() => expect(wrapper).not.toHaveAttribute('data-tip'));
        await userEvent.unhover(button);
        await userEvent.hover(button);
        await waitFor(() => expect(wrapper).toHaveAttribute('data-tip', 'Save'));
    },
};

export const Left: Story = { args: { placement: 'left' } };
