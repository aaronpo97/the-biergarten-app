import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import ChangeLocationButton from './ChangeLocationButton';

const changeLocationButtonDescription = `Ghost button under the nearby-breweries list that re-requests the browser's geolocation, letting a visitor retry after denying or after switching to a fallback location.`;

const meta = {
    title: 'Breweries/ChangeLocationButton',
    component: ChangeLocationButton,
    tags: ['autodocs'],
    parameters: {
        layout: 'centered',
        docs: {
            description: {
                component: changeLocationButtonDescription,
            },
        },
    },
    args: {
        onClick: fn(),
    },
} satisfies Meta<typeof ChangeLocationButton>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('button', { name: 'Change location' })).toBeInTheDocument();
    },
};

export const Click: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: 'Change location' }));
        await expect(args.onClick).toHaveBeenCalledTimes(1);
    },
};
