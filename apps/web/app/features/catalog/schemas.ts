import { z } from 'zod';

// The limits match the API's BeerRules and the Beer.BeerPost CHECK constraints.
export const BEER_NAME_MAX = 100;
export const BEER_DESCRIPTION_MAX = 4000;
export const BEER_ABV_MAX = 67;
export const BEER_IBU_MAX = 120;

const hasAtMostTwoDecimals = (value: number) =>
    Math.abs(value * 100 - Math.round(value * 100)) < 1e-9;

export const beerFormSchema = z.object({
    name: z
        .string()
        .trim()
        .min(1, 'Beer name is required.')
        .max(BEER_NAME_MAX, `Beer name cannot exceed ${BEER_NAME_MAX} characters.`),
    description: z
        .string()
        .trim()
        .min(1, 'Description is required.')
        .max(BEER_DESCRIPTION_MAX, `Description cannot exceed ${BEER_DESCRIPTION_MAX} characters.`),
    abv: z.coerce
        .number({ error: 'ABV must be a number.' })
        .min(0, `ABV must be between 0 and ${BEER_ABV_MAX}.`)
        .max(BEER_ABV_MAX, `ABV must be between 0 and ${BEER_ABV_MAX}.`)
        .refine(hasAtMostTwoDecimals, 'ABV can have at most two decimal places.'),
    ibu: z.coerce
        .number({ error: 'IBU must be a number.' })
        .int('IBU must be a whole number.')
        .min(0, `IBU must be between 0 and ${BEER_IBU_MAX}.`)
        .max(BEER_IBU_MAX, `IBU must be between 0 and ${BEER_IBU_MAX}.`),
    beerStyleId: z.uuid('Choose a beer style.'),
});

export type BeerFormValues = z.infer<typeof beerFormSchema>;

export type BeerFormFieldErrors = Partial<Record<keyof BeerFormValues, string[]>>;
