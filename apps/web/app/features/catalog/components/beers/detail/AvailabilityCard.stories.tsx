import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import AvailabilityCard from './AvailabilityCard';

const meta = {
    title: 'Beers/Detail/AvailabilityCard',
    component: AvailabilityCard,
    tags: ['autodocs'],
    args: { type: 'Year-round', formats: ['Draught', '473 ml can'] },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Release-type and format chips. Only rendered on full beers - lean beers have no availability claim to show.',
            },
        },
    },
} satisfies Meta<typeof AvailabilityCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const YearRound: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Year-round')).toBeInTheDocument();
        await expect(canvas.getByText('473 ml can')).toBeInTheDocument();
    },
};

export const LimitedRelease: Story = {
    args: { type: 'Limited release', formats: ['355 ml can'] },
};
