import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import StyleSpectrum from './StyleSpectrum';
import { FILLER_BEER_STYLES } from '../../utils/filler-beer-styles';
import { stylesByFamily } from '../../utils/style-lookup';

const description = `The page hero: every style as one strip of colour, ordered palest to darkest. Strips are links on pointer-capable screens and hovering or focusing one names it in the caption. At 600px and below the strips fall well under a 44px tap target, so the band renders as decoration and the grid carries navigation.`;

const meta = {
    title: 'Beer Styles/StyleSpectrum',
    component: StyleSpectrum,
    tags: ['autodocs'],
    parameters: {
        layout: 'padded',
        docs: { description: { component: description } },
    },
} satisfies Meta<typeof StyleSpectrum>;

export default meta;
type Story = StoryObj<typeof meta>;

export const EveryStyle: Story = {
    args: { styles: FILLER_BEER_STYLES },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/all 100 styles, palest to darkest/i)).toBeVisible();
        await expect(canvas.getByText(/straw to black, 1 to 40 SRM/i)).toBeVisible();
    },
};

export const SingleFamily: Story = {
    args: { styles: stylesByFamily()[2].styles },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText(/all 10 styles, palest to darkest/i)).toBeVisible();
    },
};
