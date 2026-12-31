import type { Meta, StoryObj } from '@storybook/react-vite';
import { Link } from 'react-router';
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
        postedByHref: '/users/user-42',
        postedDaysAgo: 41,
        updatedAt: '2026-12-10T14:00:00.000',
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
                    'Top card on the beer detail page: SRM swatch, style/family badges, name, brewery, rating, description, and the Check in / Want to try / Share actions. Takes plain view-model fields, so the route decides which values are real (from the Beers API) and which are filler (colour, family, rating). The route passes `actions` to show Edit and Delete to the poster of the beer.',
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
        await expect(canvas.getByRole('link', { name: 'Marta Okafor' })).toHaveAttribute(
            'href',
            '/users/user-42',
        );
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
        updatedAt: undefined,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Not yet rated')).toBeInTheDocument();
    },
};

export const OwnerActions: Story = {
    args: {
        breweryHref: '/breweries/cascade-hollow',
        actions: (
            <>
                <Link
                    to="/beers/switchyard/edit"
                    className="btn btn-sm control-compact btn-outline btn-primary"
                >
                    Edit
                </Link>
                <button type="button" className="btn btn-sm control-compact btn-outline btn-error">
                    Delete
                </button>
            </>
        ),
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('link', { name: 'Edit' })).toHaveAttribute(
            'href',
            '/beers/switchyard/edit',
        );
        await expect(canvas.getByRole('button', { name: 'Delete' })).toBeInTheDocument();
        await expect(canvas.getByRole('link', { name: 'Cascade Hollow Brewing' })).toHaveAttribute(
            'href',
            '/breweries/cascade-hollow',
        );
    },
};

export const NoColourOrFamily: Story = {
    args: {
        family: undefined,
        srm: null,
        avgRating: null,
        ratingCount: 0,
        postedDaysAgo: 0,
        updatedAt: undefined,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('Not yet rated')).toBeInTheDocument();
        await expect(canvas.getByRole('img', { name: 'Colour not recorded' })).toBeInTheDocument();
        await expect(canvas.getByText(/today/i)).toBeInTheDocument();
    },
};
