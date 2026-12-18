import { useRef } from 'react';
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
    /** The concurrency token of the beer being edited; absent when creating. */
    rowVersion?: string;
    isSubmitting: boolean;
    submitLabel: string;
    submittingLabel: string;
}

const firstError = (errors: string[] | undefined) => errors?.[0];

const BeerForm = ({
    styles,
    defaults,
    fieldErrors,
    rowVersion,
    isSubmitting,
    submitLabel,
    submittingLabel,
}: BeerFormProps) => {
    const descriptionError = firstError(fieldErrors?.description);
    const styleError = firstError(fieldErrors?.beerStyleId);
    const formRef = useRef<HTMLFormElement>(null);
    useFocusFirstInvalid(formRef, fieldErrors);

    return (
        <Form ref={formRef} method="post" className="flex flex-col gap-4">
            {rowVersion && <input type="hidden" name="rowVersion" value={rowVersion} />}

            <FormField
                id="beer-name"
                name="name"
                label="Name"
                required
                maxLength={BEER_NAME_MAX}
                defaultValue={defaults.name}
                error={firstError(fieldErrors?.name)}
            />

            <div className="space-y-1">
                <label
                    htmlFor="beer-style"
                    className="label text-sm font-semibold text-base-content"
                >
                    Style
                </label>
                <select
                    id="beer-style"
                    name="beerStyleId"
                    required
                    defaultValue={defaults.beerStyleId}
                    aria-invalid={styleError ? true : undefined}
                    aria-describedby={styleError ? 'beer-style-error' : undefined}
                    className={`select h-11 w-full text-base ${styleError ? 'select-error' : ''}`}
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

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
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
                    error={firstError(fieldErrors?.abv)}
                    hint={`0 to ${BEER_ABV_MAX}, up to two decimal places`}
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
                    error={firstError(fieldErrors?.ibu)}
                    hint={`0 to ${BEER_IBU_MAX}`}
                />
            </div>

            <div className="space-y-1">
                <label
                    htmlFor="beer-description"
                    className="label text-sm font-semibold text-base-content"
                >
                    Description
                </label>
                <textarea
                    id="beer-description"
                    name="description"
                    required
                    rows={6}
                    maxLength={BEER_DESCRIPTION_MAX}
                    defaultValue={defaults.description}
                    aria-invalid={descriptionError ? true : undefined}
                    aria-describedby={descriptionError ? 'beer-description-error' : undefined}
                    className={`textarea w-full text-base ${descriptionError ? 'textarea-error' : ''}`}
                />
                {descriptionError && (
                    <p id="beer-description-error" className="text-xs text-error m-0">
                        {descriptionError}
                    </p>
                )}
            </div>

            <SubmitButton
                isSubmitting={isSubmitting}
                idleText={submitLabel}
                submittingText={submittingLabel}
                className="btn btn-primary self-start"
            />
        </Form>
    );
};

export default BeerForm;
