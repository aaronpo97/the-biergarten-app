import type { Meta, StoryObj } from '@storybook/react-vite';
import { useState } from 'react';
import { createMemoryRouter, RouterProvider, useActionData } from 'react-router';
import { expect, userEvent, waitFor, within } from 'storybook/test';
import DeleteBeerSection from './DeleteBeerSection';

const deleteBeerSectionDescription = `The delete card of \`/beers/:id/edit\`. A dialog names the beer before the delete request. The stories run behind a memory router whose fake action records the posted intent.`;

interface HarnessProps {
    beerName: string;
    /** The message the fake action rejects the delete with; absent when the delete succeeds. */
    rejection?: string;
}

const SectionRoute = ({ beerName }: HarnessProps) => {
    const actionData = useActionData() as { intent: string; error?: string } | undefined;

    return (
        <>
            <DeleteBeerSection
                beerName={beerName}
                isDeleting={false}
                rejection={actionData?.error ? (actionData as { error: string }) : null}
            />
            <p data-testid="intent">{actionData?.intent}</p>
        </>
    );
};

const DeleteBeerSectionHarness = (props: HarnessProps) => {
    const [router] = useState(() =>
        createMemoryRouter([
            {
                path: '/',
                element: <SectionRoute {...props} />,
                action: async ({ request }) => {
                    const form = await request.formData();
                    return { intent: String(form.get('intent')), error: props.rejection };
                },
            },
        ]),
    );

    return <RouterProvider router={router} />;
};

const meta = {
    title: 'Beers/Form/DeleteBeerSection',
    component: DeleteBeerSectionHarness,
    tags: ['autodocs'],
    args: { beerName: 'Switchyard' },
    parameters: {
        usesDataRouter: true,
        docs: { description: { component: deleteBeerSectionDescription } },
    },
} satisfies Meta<typeof DeleteBeerSectionHarness>;

export default meta;
type Story = StoryObj<typeof meta>;

const confirmDelete = async (canvasElement: HTMLElement) => {
    const canvas = within(canvasElement);
    // A closing dialog stays in the accessibility tree until its transition ends.
    await userEvent.click(await waitFor(() => canvas.getByRole('button', { name: 'Delete beer' })));
    const dialog = canvas.getByRole('dialog', { name: 'Delete Switchyard?' });
    await userEvent.click(within(dialog).getByRole('button', { name: 'Delete beer' }));
    await waitFor(() => expect(canvas.getByTestId('intent')).toHaveTextContent('delete'));
    return dialog;
};

export const PostsDeleteIntent: Story = {
    play: async ({ canvasElement }) => {
        await confirmDelete(canvasElement);
    },
};

export const Cancel: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: 'Delete beer' }));
        const dialog = canvas.getByRole('dialog', { name: 'Delete Switchyard?' });
        await userEvent.click(within(dialog).getByRole('button', { name: 'Cancel' }));
        await expect(dialog).not.toHaveAttribute('open');
        await expect(canvas.getByTestId('intent')).toBeEmptyDOMElement();
    },
};

export const RejectedDeleteClosesDialog: Story = {
    args: { rejection: 'Only the person who added this beer can delete it.' },
    play: async ({ canvasElement }) => {
        const dialog = await confirmDelete(canvasElement);
        await waitFor(() => expect(dialog).not.toHaveAttribute('open'));

        // The same message a second time closes the dialog again.
        await confirmDelete(canvasElement);
        await waitFor(() => expect(dialog).not.toHaveAttribute('open'));
    },
};
