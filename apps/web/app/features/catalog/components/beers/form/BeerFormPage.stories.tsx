import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import BeerFormPage from './BeerFormPage';

const beerFormPageDescription = `The narrow column that \`/beers/new\` and \`/beers/:id/edit\` share: a back link, the page title, the name of the beer or brewery, and the page's cards.`;

const meta = {
    title: 'Beers/Form/BeerFormPage',
    component: BeerFormPage,
    tags: ['autodocs'],
    args: {
        title: 'Add a beer',
        subtitle: 'Moraine & Main Brewing',
        back: { to: '/breweries/1', label: 'Back to Moraine & Main Brewing' },
        children: (
            <div className="card bg-base-100 shadow-sm">
                <div className="card-body p-4">Page content</div>
            </div>
        ),
    },
    parameters: {
        layout: 'fullscreen',
        docs: { description: { component: beerFormPageDescription } },
    },
} satisfies Meta<typeof BeerFormPage>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('heading', { level: 1 })).toHaveTextContent('Add a beer');
        await expect(canvas.getByRole('heading', { level: 2 })).toHaveTextContent(
            'Moraine & Main Brewing',
        );
        await expect(
            canvas.getByRole('link', { name: 'Back to Moraine & Main Brewing' }),
        ).toHaveAttribute('href', '/breweries/1');
    },
};

export const TitleOnly: Story = {
    args: { subtitle: undefined, back: undefined },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.queryByRole('link')).not.toBeInTheDocument();
        await expect(canvas.queryByRole('heading', { level: 2 })).not.toBeInTheDocument();
    },
};

export const LongName: Story = {
    args: {
        subtitle: `The ${'Extraordinarily'.repeat(6)} Brewing Company`,
        back: { to: '/breweries/1', label: `Back to ${'Extraordinarily'.repeat(6)}` },
    },
};
