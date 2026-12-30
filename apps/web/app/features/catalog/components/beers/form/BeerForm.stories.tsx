import type { Meta, StoryObj } from '@storybook/react-vite';
import { useState } from 'react';
import { createMemoryRouter, redirect, RouterProvider, useActionData } from 'react-router';
import { expect, userEvent, waitFor, within } from 'storybook/test';
import { z } from 'zod';
import BeerForm, { type BeerFormDefaults } from './BeerForm';
import type { BeerStyle } from '../../../beers.server';
import { beerFormSchema, type BeerFormFieldErrors } from '../../../schemas';

const beerFormDescription = `The form that \`/beers/new\` and \`/beers/:id/edit\` share: name, style, ABV, IBU and description. The stories render the real \`BeerForm\` behind a memory router. A fake action runs the real \`beerFormSchema\` (zod), the same schema that the route actions use. On success the action redirects to a marker route, the same as the real routes redirect to the beer page.`;

const STYLES: BeerStyle[] = [
    {
        beerStyleId: '3f1c2a4e-8d4b-4c6e-9a1f-1b2c3d4e5f60',
        styleName: 'American IPA',
        description: null,
    },
    {
        beerStyleId: '7a9b8c6d-5e4f-4a3b-8c2d-1e0f9a8b7c6d',
        styleName: 'Imperial Stout',
        description: null,
    },
    {
        beerStyleId: 'c0ffee00-1234-4abc-8def-0123456789ab',
        styleName: 'Czech Pale Lager',
        description: null,
    },
];

const EMPTY: BeerFormDefaults = { name: '', description: '', abv: '', ibu: '', beerStyleId: '' };

const SWITCHYARD: BeerFormDefaults = {
    name: 'Switchyard',
    description:
        'A clear, copper-gold West Coast IPA built on Simcoe and Centennial. Grapefruit pith and pine up front.',
    abv: '6.8',
    ibu: '62',
    beerStyleId: STYLES[0]!.beerStyleId,
};

interface HarnessProps {
    defaults: BeerFormDefaults;
    rowVersion?: string;
    fieldErrors?: BeerFormFieldErrors;
    error?: string;
    submitLabel: string;
}

const BeerFormRoute = ({ defaults, rowVersion, fieldErrors, error, submitLabel }: HarnessProps) => {
    const actionData = useActionData() as { fieldErrors: BeerFormFieldErrors } | undefined;

    return (
        <div className="card w-[39.5rem] max-w-full bg-base-100 shadow-sm">
            <div className="card-body p-4">
                <BeerForm
                    styles={STYLES}
                    defaults={defaults}
                    rowVersion={rowVersion}
                    fieldErrors={actionData?.fieldErrors ?? fieldErrors}
                    error={error}
                    isSubmitting={false}
                    submitLabel={submitLabel}
                    submittingLabel="Saving…"
                />
            </div>
        </div>
    );
};

const ReloadedBeerRoute = () => {
    const [rowVersion, setRowVersion] = useState('AAAAAAAAB9E=');

    return (
        <>
            <button type="button" onClick={() => setRowVersion('AAAAAAAAB+A=')}>
                Reload the beer
            </button>
            <BeerFormRoute defaults={SWITCHYARD} rowVersion={rowVersion} submitLabel="Save" />
        </>
    );
};

const ReloadedBeerHarness = () => {
    const [router] = useState(() =>
        createMemoryRouter([{ path: '/', element: <ReloadedBeerRoute /> }]),
    );

    return <RouterProvider router={router} />;
};

const BeerFormHarness = (props: HarnessProps) => {
    const [router] = useState(() =>
        createMemoryRouter([
            {
                path: '/',
                element: <BeerFormRoute {...props} />,
                action: async ({ request }) => {
                    const form = await request.formData();
                    const parsed = beerFormSchema.safeParse(Object.fromEntries(form));
                    if (!parsed.success) {
                        return { fieldErrors: z.flattenError(parsed.error).fieldErrors };
                    }
                    return redirect('/saved');
                },
            },
            {
                path: '/saved',
                element: <p data-testid="saved">Beer saved.</p>,
            },
        ]),
    );

    return <RouterProvider router={router} />;
};

const meta = {
    title: 'Beers/Form/BeerForm',
    component: BeerFormHarness,
    tags: ['autodocs'],
    args: {
        defaults: EMPTY,
        submitLabel: 'Add beer',
    },
    parameters: {
        layout: 'centered',
        usesDataRouter: true,
        docs: {
            description: {
                component: beerFormDescription,
            },
        },
    },
} satisfies Meta<typeof BeerFormHarness>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Create: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByLabelText(/name/i)).toHaveValue('');
        await expect(canvas.getByRole('option', { name: 'Choose a style' })).toBeInTheDocument();
        await expect(canvas.getByRole('button', { name: 'Add beer' })).toBeInTheDocument();
    },
};

export const Edit: Story = {
    args: { defaults: SWITCHYARD, rowVersion: 'AAAAAAAAB9E=', submitLabel: 'Save changes' },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByLabelText(/name/i)).toHaveValue('Switchyard');
        await expect(canvas.getByLabelText(/style/i)).toHaveValue(STYLES[0]!.beerStyleId);
        await expect(canvas.getByLabelText(/abv/i)).toHaveValue(6.8);
        await expect(
            canvasElement.querySelector('input[type="hidden"][name="rowVersion"]'),
        ).toHaveValue('AAAAAAAAB9E=');
    },
};

export const KeepsOpenedRowVersion: Story = {
    render: () => <ReloadedBeerHarness />,
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: 'Reload the beer' }));
        await expect(
            canvasElement.querySelector('input[type="hidden"][name="rowVersion"]'),
        ).toHaveValue('AAAAAAAAB9E=');
    },
};

export const ShowsServerFieldErrors: Story = {
    args: {
        defaults: { ...SWITCHYARD, abv: '68' },
        fieldErrors: {
            abv: ['ABV must be between 0 and 67.'],
            beerStyleId: ['Choose a beer style.'],
        },
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByText('ABV must be between 0 and 67.')).toBeInTheDocument();
        await expect(canvas.getByLabelText(/style/i)).toHaveAttribute('aria-invalid', 'true');
        await expect(canvas.getByLabelText(/abv/i)).toHaveAccessibleDescription(
            'ABV must be between 0 and 67.',
        );
        // The style select comes before ABV in the form, so it receives focus first.
        await expect(canvas.getByLabelText(/style/i)).toHaveFocus();
    },
};

export const ShowsSubmitError: Story = {
    args: {
        defaults: SWITCHYARD,
        error: 'This beer changed after you opened it. Reload the page.',
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        const alert = canvas.getByRole('alert');
        await expect(alert).toHaveTextContent('This beer changed after you opened it.');
        await expect(alert.nextElementSibling).toBe(
            canvas.getByRole('button', { name: 'Add beer' }),
        );
        await expect(canvas.getByLabelText(/name/i)).toHaveValue('Switchyard');
    },
};

export const RejectsBlankName: Story = {
    args: { defaults: { ...SWITCHYARD, name: '' } },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        // Spaces pass the browser's `required` check, so the zod schema reports the error.
        await userEvent.type(canvas.getByLabelText(/name/i), '   ');
        await userEvent.click(canvas.getByRole('button', { name: 'Add beer' }));
        const error = await canvas.findByText('Beer name is required.');
        const nameInput = canvas.getByLabelText(/name/i);
        await expect(nameInput).toHaveAttribute('aria-invalid', 'true');
        await expect(nameInput).toHaveAttribute('aria-describedby', error.id);
        await waitFor(() => expect(nameInput).toHaveFocus());
    },
};

export const SubmitsValidBeer: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.type(canvas.getByLabelText(/name/i), 'Night Shift');
        await userEvent.selectOptions(canvas.getByLabelText(/style/i), STYLES[1]!.beerStyleId);
        await userEvent.type(canvas.getByLabelText(/abv/i), '9.2');
        await userEvent.type(canvas.getByLabelText(/ibu/i), '55');
        await userEvent.type(
            canvas.getByLabelText(/description/i),
            'Opaque and glossy, with cocoa nib and espresso.',
        );
        await userEvent.click(canvas.getByRole('button', { name: 'Add beer' }));
        await expect(await canvas.findByTestId('saved')).toBeInTheDocument();
    },
};
