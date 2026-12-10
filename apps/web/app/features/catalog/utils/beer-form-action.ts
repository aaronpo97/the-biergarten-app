import { z } from 'zod';
import { BeerMutationError } from '../beers.server';
import { beerFormSchema, type BeerFormFieldErrors, type BeerFormValues } from '../schemas';

export interface BeerFormActionError {
    error: string | null;
    fieldErrors: BeerFormFieldErrors | null;
}

/** Validates a submitted beer form, or returns the field errors to show on it. */
export const parseBeerForm = (
    form: FormData,
): { values: BeerFormValues } | { failure: BeerFormActionError } => {
    const result = beerFormSchema.safeParse(Object.fromEntries(form));
    if (!result.success) {
        return {
            failure: { error: null, fieldErrors: z.flattenError(result.error).fieldErrors },
        };
    }
    return { values: result.data };
};

/** Turns an API rejection into a form error; rethrows every other failure. */
export const toBeerFormFailure = (err: unknown): BeerFormActionError => {
    if (err instanceof BeerMutationError) return { error: err.message, fieldErrors: null };
    throw err;
};
