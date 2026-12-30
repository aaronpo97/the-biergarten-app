import type { Meta, StoryObj } from '@storybook/react-vite';
import { useState } from 'react';
import { expect, userEvent, within } from 'storybook/test';
import { useExclusiveOpen } from '../../../../../hooks/useExclusiveOpen';
import SectionCard from './SectionCard';

const sectionCardDescription = `Card used on the account settings page to hold one form. A closed section shows an Edit button, and an open section shows its form. These stories cover both states, the focus move into the form, and the one-open-at-a-time behavior.`;

const SectionCardDemo = (props: React.ComponentProps<typeof SectionCard>) => {
    const [open, setOpen] = useState(props.open);
    return (
        <div className="w-full max-w-md">
            <SectionCard {...props} open={open} onEdit={() => setOpen(true)} />
        </div>
    );
};

const meta = {
    title: 'Account/SectionCard',
    component: SectionCard,
    tags: ['autodocs'],
    args: {
        title: 'Password',
        description: 'Change the password used to sign in.',
        open: false,
        onEdit: () => undefined,
        children: (
            <label className="flex flex-col gap-1 text-sm">
                Form fields go here.
                <input className="input w-full" aria-label="New value" />
            </label>
        ),
    },
    parameters: {
        layout: 'centered',
        docs: {
            description: {
                component: sectionCardDescription,
            },
        },
    },
    render: (args) => <SectionCardDemo {...args} />,
} satisfies Meta<typeof SectionCard>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Closed: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByRole('button', { name: 'Edit password' })).toBeInTheDocument();
        await expect(canvas.queryByLabelText('New value')).not.toBeInTheDocument();
    },
};

export const Open: Story = {
    args: {
        open: true,
    },
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await expect(canvas.getByLabelText('New value')).not.toHaveFocus();
        await expect(
            canvas.queryByRole('button', { name: 'Edit password' }),
        ).not.toBeInTheDocument();
    },
};

export const EditOpensAndFocusesTheForm: Story = {
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);
        await userEvent.click(canvas.getByRole('button', { name: 'Edit password' }));
        await expect(canvas.getByLabelText('New value')).toHaveFocus();
    },
};

const ExclusiveSectionsDemo = () => {
    const sections = useExclusiveOpen<'password' | 'email'>();
    return (
        <div className="flex w-full max-w-md flex-col gap-2">
            <SectionCard
                title="Password"
                description="Change the password used to sign in."
                open={sections.isOpen('password')}
                onEdit={() => sections.toggle('password')}
            >
                <p>Password fields.</p>
            </SectionCard>
            <SectionCard
                title="Email"
                description="Change the email on the account."
                open={sections.isOpen('email')}
                onEdit={() => sections.toggle('email')}
            >
                <p className="text-sm">Email fields.</p>
            </SectionCard>
        </div>
    );
};

export const OneSectionOpenAtATime: Story = {
    render: () => <ExclusiveSectionsDemo />,
    play: async ({ canvasElement }) => {
        const canvas = within(canvasElement);

        await userEvent.click(canvas.getByRole('button', { name: 'Edit password' }));
        await expect(canvas.getByText('Password fields.')).toBeInTheDocument();

        await userEvent.click(canvas.getByRole('button', { name: 'Edit email' }));
        await expect(canvas.getByText('Email fields.')).toBeInTheDocument();
        await expect(canvas.queryByText('Password fields.')).not.toBeInTheDocument();
        await expect(canvas.getByRole('button', { name: 'Edit password' })).toBeInTheDocument();
    },
};
