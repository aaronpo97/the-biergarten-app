import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, fn, userEvent, within } from 'storybook/test';
import BeerHeroCard from './BeerHeroCard';

const meta = {
    title: 'Beers/Detail/BeerHeroCard',
    component: BeerHeroCard,
    tags: ['autodocs'],
    args: {
        name: 'Switchyard',
        brewery: 'Cascade Hollow Brewing',
        place: 'Portland, Oregon',
        style: 'American IPA',
        family: 'India Pale Ale',
        srm: 7,
        avgRating: 3.7,
        ratingCount: 96,
        description:
            'A clear, copper-gold West Coast IPA built on Simcoe and Centennial. Grapefruit pith and pine up front, a dry biscuit middle and a bitterness that clears quickly.',
        postedBy: 'Marta Okafor',
        postedDaysAgo: 41,
        updatedLabel: '6 days ago',
        wantToTry: false,
        onToggleWantToTry: fn(),
        onCheckIn: fn(),
        onShare: fn(),
    },
    parameters: {
        layout: 'padded',
        docs: {
            description: {
                component:
                    'Top card on the beer detail page: SRM swatch, style/family badges, name, brewery, rating, description, and the Check in / Want to try / Share actions. Takes plain view-model fields rather than a FillerBeer, so the route owns all richness-tier branching.',
            },
        },
    },
} satisfies Meta<typeof BeerHeroCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const FullBeer: Story = {
    play: async ({ args, canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { name: 'Switchyard' })).toBeInTheDocument();
        await userEvent.click(canvas.getByRole('button', { name: /check in/i }));
        await expect(args.onCheckIn).toHaveBeenCalledOnce();
    },
};

export const WantToTrySaved: Story = {
    args: { wantToTry: true },
};

export const LeanBeerNotYetRated: Story = {
    args: {
        name: 'Orchard Weather',
        brewery: 'Rail Spur Brewing',
        place: 'Bamberg, Germany',
        style: 'Fruited Gose',
        family: 'Sour',
        srm: 5,
        avgRating: 0,
        ratingCount: 0,
        description: undefined,
        postedBy: undefined,
        postedDaysAgo: undefined,
        updatedLabel: undefined,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Not yet rated')).toBeInTheDocument();
    },
};
