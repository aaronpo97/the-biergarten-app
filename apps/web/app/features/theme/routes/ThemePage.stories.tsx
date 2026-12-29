import type { Meta, StoryObj } from '@storybook/react-vite';
import { useMemo } from 'react';
import { createMemoryRouter, RouterProvider } from 'react-router';
import { expect, userEvent, within } from 'storybook/test';
import ThemePage from './theme';
import { biergartenThemes, defaultThemeName, themeCookieName } from '../themes';

const ThemePageHarness = () => {
    const router = useMemo(
        () =>
            createMemoryRouter([
                {
                    id: 'root',
                    path: '/',
                    loader: () => ({ theme: defaultThemeName }),
                    element: <ThemePage />,
                },
            ]),
        [],
    );

    return <RouterProvider router={router} />;
};

const meta = {
    title: 'Themes/Theme guide page',
    component: ThemePageHarness,
    parameters: { layout: 'fullscreen', usesDataRouter: true },
} satisfies Meta<typeof ThemePageHarness>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);

        await expect(await canvas.findByRole('heading', { name: 'Theme guide' })).toBeVisible();

        const table = within(canvas.getByRole('table', { name: 'Colour tokens by theme' }));
        for (const theme of biergartenThemes) {
            await expect(table.getByRole('columnheader', { name: theme.shortLabel })).toBeVisible();
        }
        await expect(table.getAllByRole('rowheader')).toHaveLength(11);

        for (const name of ['Colour tokens', 'Type', 'Components']) {
            await expect(canvas.getByRole('heading', { name })).toBeVisible();
        }
    },
};

export const PickATheme: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        const lager = await canvas.findByRole('radio', { name: 'Biergarten Lager' });
        const stout = canvas.getByRole('radio', { name: 'Biergarten Stout' });
        const previousTheme = document.documentElement.getAttribute('data-theme');

        try {
            await expect(lager).toBeChecked();
            await userEvent.click(stout);

            await expect(stout).toBeChecked();
            await expect(document.documentElement).toHaveAttribute(
                'data-theme',
                'biergarten-stout',
            );
            await expect(document.cookie).toContain(`${themeCookieName}=biergarten-stout`);
        } finally {
            document.cookie = `${themeCookieName}=; path=/; max-age=0`;
            if (previousTheme) {
                document.documentElement.setAttribute('data-theme', previousTheme);
            } else {
                document.documentElement.removeAttribute('data-theme');
            }
        }
    },
};

export const PickAFlavour: Story = {
    play: async ({ canvasElement }) => {
        const group = within(await within(canvasElement).findByRole('group', { name: 'Flavour' }));
        const any = group.getByRole('button', { name: 'Any' });
        const hoppy = group.getByRole('button', { name: 'Hoppy' });

        await expect(any).toHaveAttribute('aria-pressed', 'true');
        await userEvent.click(hoppy);
        await expect(hoppy).toHaveAttribute('aria-pressed', 'true');
        await expect(any).toHaveAttribute('aria-pressed', 'false');
    },
};
