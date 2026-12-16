import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import Avatar, { AVATAR_COLOURS } from './Avatar';

const THEMES = ['biergarten-lager', 'biergarten-stout', 'biergarten-cassis', 'biergarten-weizen'];

// Resolves any CSS colour (including oklch) to sRGB through a 1 x 1 canvas.
const toRgb = (colour: string): [number, number, number] => {
    const context = document.createElement('canvas').getContext('2d')!;
    context.fillStyle = colour;
    context.fillRect(0, 0, 1, 1);
    const [r, g, b] = context.getImageData(0, 0, 1, 1).data;
    return [r, g, b];
};

const luminance = ([r, g, b]: [number, number, number]) => {
    const [lr, lg, lb] = [r, g, b].map((c) => {
        const s = c / 255;
        return s <= 0.04045 ? s / 12.92 : ((s + 0.055) / 1.055) ** 2.4;
    });
    return 0.2126 * lr + 0.7152 * lg + 0.0722 * lb;
};

const contrast = (a: string, b: string) => {
    const [high, low] = [luminance(toRgb(a)), luminance(toRgb(b))].sort((x, y) => y - x);
    return (high + 0.05) / (low + 0.05);
};

const meta = {
    title: 'Beers/Avatar',
    component: Avatar,
    tags: ['autodocs'],
    args: { initials: 'DS' },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Initials avatar shared by ActivityCard, CommentItem and CommentsCard. Pass `colourIndex` to cycle through a palette for a list of different people; omit it for the fixed current-user colour.',
            },
        },
    },
} satisfies Meta<typeof Avatar>;

export default meta;
type Story = StoryObj<typeof meta>;

export const CurrentUser: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('DS')).toBeInTheDocument();
    },
};

export const CycledColour: Story = {
    args: { colourIndex: 2 },
};

export const PaletteContrastInAllThemes: Story = {
    render: (args) => (
        <div className="flex flex-col gap-2">
            {THEMES.map((theme) => (
                <div key={theme} data-theme={theme} className="flex gap-2 p-2">
                    {AVATAR_COLOURS.map((colour, index) => (
                        <Avatar key={colour} {...args} colourIndex={index} />
                    ))}
                </div>
            ))}
        </div>
    ),
    play: async ({ canvasElement }) => {
        const initials = within(canvasElement).getAllByText('DS');
        await expect(initials).toHaveLength(THEMES.length * AVATAR_COLOURS.length);
        for (const span of initials) {
            const circle = span.parentElement!;
            const ratio = contrast(
                getComputedStyle(circle).color,
                getComputedStyle(circle).backgroundColor,
            );
            await expect(ratio).toBeGreaterThanOrEqual(4.5);
        }
    },
};
