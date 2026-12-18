import { forwardRef, useId, useState, type FormEvent } from 'react';
import StarRating from '../../../../../components/ui/StarRating';

export interface CheckInPayload {
    rating: number;
    format: string;
    venue: string;
    note: string;
}

interface CheckInModalProps {
    beerName: string;
    onSubmit: (payload: CheckInPayload) => void;
}

const FORMATS = ['Draught', 'Bottle', 'Can'];
const EMPTY_FORM: CheckInPayload = { rating: 0, format: FORMATS[0], venue: '', note: '' };

// Validation must run before the dialog closes, so only Cancel/backdrop use
// method="dialog"; the Save button submits a plain form instead.
const CheckInModal = forwardRef<HTMLDialogElement, CheckInModalProps>(
    ({ beerName, onSubmit }, ref) => {
        const formId = useId();
        const titleId = useId();
        const [form, setForm] = useState(EMPTY_FORM);
        const [showError, setShowError] = useState(false);

        const handleSubmit = (e: FormEvent) => {
            e.preventDefault();
            if (form.rating === 0) {
                setShowError(true);
                return;
            }
            onSubmit({ ...form, venue: form.venue.trim() || 'Home', note: form.note.trim() });
            setForm(EMPTY_FORM);
            setShowError(false);
        };

        return (
            <dialog ref={ref} className="modal" aria-labelledby={titleId}>
                <div className="modal-box">
                    <h3 id={titleId} className="font-bold text-lg">
                        Check in: {beerName}
                    </h3>
                    <form id={formId} onSubmit={handleSubmit} className="flex flex-col gap-4 mt-4">
                        <fieldset className="flex flex-col gap-1.5">
                            <legend className="sr-only">Rating out of 5</legend>
                            <StarRating
                                value={form.rating}
                                onChange={(rating) => {
                                    setForm((prev) => ({ ...prev, rating }));
                                    setShowError(false);
                                }}
                                size="xl"
                            />
                        </fieldset>
                        <div>
                            <div className="text-sm font-medium mb-1.5">Serving</div>
                            <div className="join" role="group" aria-label="Serving format">
                                {FORMATS.map((f) => (
                                    <button
                                        key={f}
                                        type="button"
                                        onClick={() => setForm((prev) => ({ ...prev, format: f }))}
                                        aria-pressed={form.format === f}
                                        className={`btn btn-sm join-item ${form.format === f ? 'btn-active' : ''}`}
                                    >
                                        {f}
                                    </button>
                                ))}
                            </div>
                        </div>
                        <label className="flex flex-col gap-1.5 text-sm font-medium">
                            Where are you drinking it?
                            <input
                                type="text"
                                value={form.venue}
                                onChange={(e) =>
                                    setForm((prev) => ({ ...prev, venue: e.target.value }))
                                }
                                placeholder="Venue or Home"
                                className="input w-full"
                            />
                        </label>
                        <label className="flex flex-col gap-1.5 text-sm font-medium">
                            Tasting note (optional)
                            <textarea
                                value={form.note}
                                onChange={(e) =>
                                    setForm((prev) => ({ ...prev, note: e.target.value }))
                                }
                                placeholder="Aroma, flavour, finish"
                                className="textarea w-full"
                            />
                        </label>
                        {showError && (
                            <p role="alert" className="text-sm text-error m-0">
                                Choose a star rating to continue.
                            </p>
                        )}
                    </form>
                    <div className="modal-action">
                        <button type="submit" form={formId} className="btn btn-primary">
                            Save check-in
                        </button>
                        <form method="dialog">
                            <button className="btn">Cancel</button>
                        </form>
                    </div>
                </div>
                <form method="dialog" className="modal-backdrop">
                    <button>close</button>
                </form>
            </dialog>
        );
    },
);

CheckInModal.displayName = 'CheckInModal';

export default CheckInModal;
