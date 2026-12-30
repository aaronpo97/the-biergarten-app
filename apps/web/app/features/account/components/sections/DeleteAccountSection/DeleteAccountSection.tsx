import { Dialog, DialogPanel, DialogTitle } from '@headlessui/react';
import { WarningTriangle } from 'iconoir-react';
import { useState } from 'react';
import { useNavigation, useSubmit } from 'react-router';
import { useSectionError } from '../../../hooks/useSectionError';
import type { ActionResult } from '../../../types';

interface DeleteAccountSectionProps {
    userAccountId: string;
    result: ActionResult | undefined;
}

const DeleteAccountSection = ({ userAccountId, result }: DeleteAccountSectionProps) => {
    const navigation = useNavigation();
    const submit = useSubmit();
    const [dialogOpen, setDialogOpen] = useState(false);
    const isSubmitting = navigation.formData?.get('intent') === 'delete';

    useSectionError(result, 'delete');

    return (
        <>
            <section className="card border border-error bg-base-100 shadow">
                <div className="card-body gap-2 p-4">
                    <div>
                        <h2 className="card-title text-lg leading-tight text-error">
                            Delete Account
                        </h2>
                        <p className="mt-1 text-base text-base-content/70">
                            Permanently removes your account and data.
                        </p>
                    </div>
                    <button
                        type="button"
                        className="btn btn-error w-full"
                        onClick={() => setDialogOpen(true)}
                    >
                        Delete account
                    </button>
                </div>
            </section>

            <Dialog
                open={dialogOpen}
                onClose={() => setDialogOpen(false)}
                className="relative z-50"
            >
                <div className="fixed inset-0 bg-black/40" aria-hidden="true" />
                <div className="fixed inset-0 flex items-center justify-center p-4">
                    <DialogPanel className="card w-full max-w-sm bg-base-100 shadow-xl">
                        <div className="card-body items-center text-center gap-3">
                            <WarningTriangle className="size-10 text-error" aria-hidden="true" />
                            <DialogTitle className="text-lg font-bold">
                                Delete your account?
                            </DialogTitle>
                            <p className="text-sm text-base-content/70">
                                This action is permanent and cannot be reversed. Account ID{' '}
                                <span className="font-mono text-xs">{userAccountId}</span> and all
                                associated data will be removed.
                            </p>
                            <div className="flex flex-col gap-2 w-full pt-2">
                                <button
                                    type="button"
                                    className="btn btn-error btn-sm w-full"
                                    disabled={isSubmitting}
                                    onClick={() => submit({ intent: 'delete' }, { method: 'post' })}
                                >
                                    {isSubmitting ? (
                                        <>
                                            <span className="loading loading-spinner loading-sm" />{' '}
                                            Deleting…
                                        </>
                                    ) : (
                                        'Yes, delete my account'
                                    )}
                                </button>
                                <button
                                    type="button"
                                    className="btn btn-ghost btn-sm w-full"
                                    onClick={() => setDialogOpen(false)}
                                >
                                    Cancel
                                </button>
                            </div>
                        </div>
                    </DialogPanel>
                </div>
            </Dialog>
        </>
    );
};

export default DeleteAccountSection;
