import { useEffect, useRef } from 'react';
import { Form } from 'react-router';
import { showErrorToast } from '../../../../../components/ui/toast/toast';

interface DeleteBeerSectionProps {
    beerName: string;
    isDeleting: boolean;
    /** The API's reason for a rejected delete: a new object for each rejected attempt. */
    rejection?: { error: string | null } | null;
}

/** The delete card of the edit page. It posts `intent=delete` after the person confirms. */
const DeleteBeerSection = ({ beerName, isDeleting, rejection }: DeleteBeerSectionProps) => {
    const dialogRef = useRef<HTMLDialogElement>(null);

    // Keyed on the object, so a second rejection with the same message also reports. The dialog
    // closes because the error toast sits below an open modal dialog.
    useEffect(() => {
        if (!rejection?.error) return;
        dialogRef.current?.close();
        showErrorToast(rejection.error);
    }, [rejection]);

    return (
        <div className="card border border-error bg-base-100 shadow-sm">
            <div className="card-body gap-2 p-4">
                <h2 className="m-0 font-serif text-lg leading-tight font-bold text-error">
                    Delete beer
                </h2>
                <p className="m-0 text-base text-base-content/70">
                    Removes this beer from the brewery.
                </p>
                <button
                    type="button"
                    onClick={() => dialogRef.current?.showModal()}
                    className="btn h-9 w-full btn-error pointer-coarse:h-10"
                >
                    Delete beer
                </button>
            </div>

            <dialog ref={dialogRef} className="modal" aria-labelledby="delete-beer-title">
                <div className="modal-box">
                    <h2 id="delete-beer-title" className="m-0 font-serif text-2xl font-bold">
                        Delete {beerName}?
                    </h2>
                    <p className="text-base-content/70">
                        This removes the beer and its comments for everyone. You cannot undo this.
                    </p>
                    <div className="modal-action">
                        <form method="dialog">
                            <button type="submit" className="btn">
                                Cancel
                            </button>
                        </form>
                        <Form method="post">
                            <input type="hidden" name="intent" value="delete" />
                            <button type="submit" className="btn btn-error" disabled={isDeleting}>
                                {isDeleting && (
                                    <span
                                        className="loading loading-sm loading-spinner"
                                        aria-hidden="true"
                                    />
                                )}
                                {isDeleting ? 'Deleting…' : 'Delete beer'}
                            </button>
                        </Form>
                    </div>
                </div>
                <form method="dialog" className="modal-backdrop">
                    <button type="submit">Close</button>
                </form>
            </dialog>
        </div>
    );
};

export default DeleteBeerSection;
