import type { Meta, StoryObj } from '@storybook/react-vite';
import { expect, within } from 'storybook/test';
import DashboardView from './DashboardView';

const dashboardViewDescription = `The dashboard page: the session card above the auth flow card, stacked at all widths.`;

const meta = {
    title: 'Account/DashboardView',
    component: DashboardView,
    parameters: {
        layout: 'fullscreen',
        docs: {
            description: {
                component: dashboardViewDescription,
            },
        },
    },
    // Cancels the preview padding so the page has the viewport width.
    decorators: [
        (Story) => (
            <div className="-m-6 flex min-h-dvh flex-col">
                <Story />
            </div>
        ),
    ],
    args: {
        username: 'milanashevchuk',
        userAccountId: '0b6f5a3e-4c21-4a8e-9d7b-2f1e8c6a1d34',
    },
} satisfies Meta<typeof DashboardView>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(
            canvas.getByRole('heading', { level: 1, name: 'Welcome, milanashevchuk!' }),
        ).toBeInTheDocument();
        await expect(
            canvas.getByRole('heading', { level: 2, name: 'Auth Flow Demo' }),
        ).toBeInTheDocument();
    },
};
