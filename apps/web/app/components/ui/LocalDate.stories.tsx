import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import LocalDate, { formatApiDate, parseApiDate } from './LocalDate';

const meta = {
    title: 'UI/LocalDate',
    component: LocalDate,
    tags: ['autodocs'],
    parameters: {
        layout: 'centered',
        docs: {
            description: {
                component:
                    "Shows an API timestamp as a date in the viewer's time zone. The server render uses UTC, and the date switches to the viewer's zone after hydration.",
            },
        },
    },
} satisfies Meta<typeof LocalDate>;

export default meta;
type Story = StoryObj<typeof meta>;

// 00:30 UTC on 16 December is the evening of 15 December in Halifax.
const EVENING_EDIT = '2026-12-16T00:30:00.000';

export const OffsetlessApiTimestamp: Story = {
    args: { value: EVENING_EDIT },
    play: async ({ canvasElement }) => {
        await expect(parseApiDate(EVENING_EDIT).toISOString()).toBe('2026-12-16T00:30:00.000Z');
        await expect(parseApiDate('2026-12-16T00:30:00+02:00').toISOString()).toBe(
            '2026-12-15T22:30:00.000Z',
        );
        await expect(parseApiDate('2026-12-16').toISOString()).toBe('2026-12-16T00:00:00.000Z');
        await expect(() => parseApiDate('not a date')).toThrow(
            'parseApiDate: "not a date" is not a valid API timestamp.',
        );
        await expect(formatApiDate(EVENING_EDIT, 'America/Halifax')).toBe('15 December 2026');
        await expect(formatApiDate(EVENING_EDIT, 'UTC')).toBe('16 December 2026');

        const time = within(canvasElement).getByText(formatApiDate(EVENING_EDIT));
        await expect(time.tagName).toBe('TIME');
        await expect(time).toHaveAttribute('dateTime', '2026-12-16T00:30:00.000Z');
    },
};
