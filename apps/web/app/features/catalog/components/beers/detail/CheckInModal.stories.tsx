import { useEffect, useRef } from 'react';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import CheckInModal from './CheckInModal';

const meta = {
    title: 'Beers/Detail/CheckInModal',
    component: CheckInModal,
    tags: ['autodocs'],
    args: { beerName: 'Switchyard', onSubmit: fn() },
    render: (args) => {
        const ref = useRef<HTMLDialogElement>(null);
        useEffect(() => {
            ref.current?.showModal();
        }, []);
        return <CheckInModal {...args} ref={ref} />;
    },
    parameters: {
        layout: 'fullscreen',
        docs: {
            description: {
                component:
                    'Native <dialog> check-in form: star rating, serving format, venue, and an optional tasting note. Shown open here via showModal() on mount.',
            },
        },
    },
} satisfies Meta<typeof CheckInModal>;

export default meta;
type Story = StoryObj<typeof meta>;

export const HasAccessibleName: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByRole('dialog', { name: 'Check in: Switchyard' }),
        ).toBeInTheDocument();
    },
};

export const RequiresRating: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: 'Save check-in' }));
        await expect(canvas.getByRole('alert')).toHaveTextContent(/choose a star rating/i);
    },
};

export const SubmitsPayload: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('radio', { name: 'Rate 4 of 5' }));
        await userEvent.click(canvas.getByRole('button', { name: 'Can' }));
        await userEvent.type(canvas.getByPlaceholderText('Venue or Home'), 'Home');
        await userEvent.click(canvas.getByRole('button', { name: 'Save check-in' }));
        await expect(args.onSubmit).toHaveBeenCalledWith({
            rating: 4,
            format: 'Can',
            venue: 'Home',
            note: '',
        });
    },
};
