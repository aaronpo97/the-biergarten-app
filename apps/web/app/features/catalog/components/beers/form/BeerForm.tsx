import { useRef, useState } from 'react';
import { Form } from 'react-router';
import FormField from '../../../../../components/ui/forms/FormField';
import SubmitButton from '../../../../../components/ui/forms/SubmitButton';
import { useFocusFirstInvalid } from '../../../../../components/ui/forms/useFocusFirstInvalid';
import type { BeerStyle } from '../../../beers.server';
import {
    BEER_ABV_MAX,
    BEER_DESCRIPTION_MAX,
    BEER_IBU_MAX,
    BEER_NAME_MAX,
    type BeerFormFieldErrors,
} from '../../../schemas';

export interface BeerFormDefaults {
    name: string;
    description: string;
    abv: string;
    ibu: string;
    beerStyleId: string;
}

interface BeerFormProps {
    styles: BeerStyle[];
    defaults: BeerFormDefaults;
    fieldErrors?: BeerFormFieldErrors | null;
    /** The API's reason for a rejected submit, shown above the submit button. */
    error?: string | null;
    /** The concurrency token of the beer being edited; absent when creating. */
    rowVersion?: string;
    isSubmitting: boolean;
    submitLabel: string;
    submittingLabel: string;
}

const firstError = (errors: string[] | undefined) => errors?.[0];

const FIELD = 'flex flex-col gap-1';
const LABEL = 'text-sm font-semibold';
const CONTROL = 'w-full text-base';
const inputClass = (error: string | undefined) =>
    `input h-9.5 ${CONTROL} ${error ? 'input-error' : ''}`;

const BeerForm = ({
    styles,
    defaults,
    fieldErrors,
    error,
    rowVersion,
    isSubmitting,
    submitLabel,
    submittingLabel,
}: BeerFormProps) => {
    const descriptionError = firstError(fieldErrors?.description);
    const styleError = firstError(fieldErrors?.beerStyleId);
    const nameError = firstError(fieldErrors?.name);
    const abvError = firstError(fieldErrors?.abv);
    const ibuError = firstError(fieldErrors?.ibu);
    const formRef = useRef<HTMLFormElement>(null);
    useFocusFirstInvalid(formRef, fieldErrors);
    // The token from when the form opened. A rejected action reloads the beer while the fields
    // keep their values, so a newer token would let the next save overwrite the other edit.
    const [openedRowVersion] = useState(rowVersion);

    return (
        <Form ref={formRef} method="post" className="flex flex-col gap-2">
            {openedRowVersion && <input type="hidden" name="rowVersion" value={openedRowVersion} />}

            <FormField
                id="beer-name"
                name="name"
                label="Name"
                required
                maxLength={BEER_NAME_MAX}
                defaultValue={defaults.name}
                error={nameError}
                className={FIELD}
                labelClassName={LABEL}
                inputClassName={inputClass(nameError)}
            />

            <div className={FIELD}>
                <label htmlFor="beer-style" className={LABEL}>
                    Style
                </label>
                <select
                    id="beer-style"
                    name="beerStyleId"
                    required
                    defaultValue={defaults.beerStyleId}
                    aria-invalid={styleError ? true : undefined}
                    aria-describedby={styleError ? 'beer-style-error' : undefined}
                    className={`select h-9.5 ${CONTROL} ${styleError ? 'select-error' : ''}`}
                >
                    <option value="" disabled>
                        Choose a style
                    </option>
                    {styles.map((style) => (
                        <option key={style.beerStyleId} value={style.beerStyleId}>
                            {style.styleName}
                        </option>
                    ))}
                </select>
                {styleError && (
                    <p id="beer-style-error" className="text-xs text-error m-0">
                        {styleError}
                    </p>
                )}
            </div>

            <div className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,14rem),1fr))] gap-2">
                <FormField
                    id="beer-abv"
                    name="abv"
                    label="ABV (%)"
                    type="number"
                    inputMode="decimal"
                    required
                    min={0}
                    max={BEER_ABV_MAX}
                    step={0.01}
                    defaultValue={defaults.abv}
                    error={abvError}
                    className={FIELD}
                    labelClassName={LABEL}
                    inputClassName={inputClass(abvError)}
                />
                <FormField
                    id="beer-ibu"
                    name="ibu"
                    label="IBU"
                    type="number"
                    inputMode="numeric"
                    required
                    min={0}
                    max={BEER_IBU_MAX}
                    step={1}
                    defaultValue={defaults.ibu}
                    error={ibuError}
                    className={FIELD}
                    labelClassName={LABEL}
                    inputClassName={inputClass(ibuError)}
                />
            </div>

            <div className={FIELD}>
                <label htmlFor="beer-description" className={LABEL}>
                    Description
                </label>
                <textarea
                    id="beer-description"
                    name="description"
                    required
                    rows={5}
                    maxLength={BEER_DESCRIPTION_MAX}
                    defaultValue={defaults.description}
                    aria-invalid={descriptionError ? true : undefined}
                    aria-describedby={descriptionError ? 'beer-description-error' : undefined}
                    className={`textarea ${CONTROL} ${descriptionError ? 'textarea-error' : ''}`}
                />
                {descriptionError && (
                    <p id="beer-description-error" className="text-xs text-error m-0">
                        {descriptionError}
                    </p>
                )}
            </div>

            {error && (
                <div role="alert" className="alert alert-error">
                    {error}
                </div>
            )}

            <SubmitButton
                isSubmitting={isSubmitting}
                idleText={submitLabel}
                submittingText={submittingLabel}
                className="btn mt-2 h-9 w-full btn-primary pointer-coarse:h-10"
            />
        </Form>
    );
};

export default BeerForm;
