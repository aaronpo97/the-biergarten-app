import type { FillerBeerStyle } from './filler-beer-styles';
import { formatIbuRange, formatSrmRange } from './style-lookup';
import { MAX_SRM } from './srm-colour';

// IBU's ceiling matches CHK_BeerPost_IBU in 05-Beer/02-BeerPost.sql. No seeded
// style exceeds 14% ABV, so the ABV axis tops out there rather than at the
// column's 67% limit, which would squash every style into the bottom fifth.
const MAX_IBU = 120;
const MAX_ABV = 14;

const midpoint = (low: number, high: number) => (low + high) / 2;

const percentOf = (value: number, max: number) => Math.round((Math.min(value, max) / max) * 100);

export interface TasteAxis {
    id: 'colour' | 'bitterness' | 'strength' | 'sweetness';
    label: string;
    lowLabel: string;
    highLabel: string;
    value: number | null;
    readout: string;
}

export const tasteAxesFor = (style: FillerBeerStyle): TasteAxis[] => [
    {
        id: 'colour',
        label: 'Colour',
        lowLabel: 'Pale',
        highLabel: 'Black',
        value: percentOf(midpoint(style.minSrm, style.maxSrm), MAX_SRM),
        readout: formatSrmRange(style),
    },
    {
        id: 'bitterness',
        label: 'Bitterness',
        lowLabel: 'Malty',
        highLabel: 'Hoppy',
        value: percentOf(midpoint(style.minIbu, style.maxIbu), MAX_IBU),
        readout: formatIbuRange(style),
    },
    {
        id: 'strength',
        label: 'Strength',
        lowLabel: 'Sessionable',
        highLabel: 'Sipping',
        value: percentOf(midpoint(style.minAbv, style.maxAbv), MAX_ABV),
        readout: `${style.minAbv}–${style.maxAbv}% ABV`,
    },
    {
        id: 'sweetness',
        label: 'Sweetness',
        lowLabel: 'Dry',
        highLabel: 'Sweet',
        value: null,
        readout: 'Not measured yet',
    },
];

// Bucket thresholds are editorial judgement, not published figures; the hints
// state the numbers so nobody has to guess what "malty" was taken to mean.
export const BITTERNESS_BUCKETS = [
    { id: 'malty', label: 'Malty', hint: 'Under 25 IBU', ceiling: 25 },
    { id: 'balanced', label: 'Balanced', hint: '25 to 45 IBU', ceiling: 45 },
    { id: 'hoppy', label: 'Hoppy', hint: 'Over 45 IBU', ceiling: Number.POSITIVE_INFINITY },
] as const;

export const STRENGTH_BUCKETS = [
    { id: 'sessionable', label: 'Sessionable', hint: 'Under 5% ABV', ceiling: 5 },
    { id: 'middling', label: 'Middling', hint: '5 to 7.5% ABV', ceiling: 7.5 },
    { id: 'strong', label: 'Strong', hint: 'Over 7.5% ABV', ceiling: Number.POSITIVE_INFINITY },
] as const;

export type BitternessBucketId = (typeof BITTERNESS_BUCKETS)[number]['id'];
export type StrengthBucketId = (typeof STRENGTH_BUCKETS)[number]['id'];

export const bitternessBucketFor = (style: FillerBeerStyle): BitternessBucketId =>
    (
        BITTERNESS_BUCKETS.find(
            (bucket) => midpoint(style.minIbu, style.maxIbu) <= bucket.ceiling,
        ) ?? BITTERNESS_BUCKETS[2]
    ).id;

export const strengthBucketFor = (style: FillerBeerStyle): StrengthBucketId =>
    (
        STRENGTH_BUCKETS.find((bucket) => midpoint(style.minAbv, style.maxAbv) <= bucket.ceiling) ??
        STRENGTH_BUCKETS[2]
    ).id;

export interface GlossaryEntry {
    term: string;
    unit?: { code: string; name: string };
    definition: string;
    lowLabel: string;
    highLabel: string;
    note: string;
    available: boolean;
}

export const TASTE_GLOSSARY: GlossaryEntry[] = [
    {
        term: 'Pale or black',
        unit: { code: 'SRM', name: 'Colour' },
        definition:
            'Colour comes from the malt. The longer and hotter it is kilned or roasted, the darker the beer, and the flavour moves from bread crust toward chocolate and coffee. Dark does not always mean strong or heavy.',
        lowLabel: '1 · pale straw',
        highLabel: '40 · black',
        note: 'SRM is a lab reading of colour. Low numbers are pale, and 40 looks black.',
        available: true,
    },
    {
        term: 'Malty or hoppy',
        unit: { code: 'IBU', name: 'Hop bitterness' },
        definition:
            'Malt tastes of bread, toast or caramel. Hops bring bitterness, plus aromas such as citrus and pine. A beer leans toward whichever you notice more.',
        lowLabel: 'Malt leads',
        highLabel: 'Hops lead',
        note: 'IBU measures bitterness from hops. Sweet malt can make a high number taste gentle, and it says nothing about aroma.',
        available: true,
    },
    {
        term: 'Sessionable or sipping',
        unit: { code: 'ABV', name: 'Alcohol by volume' },
        definition:
            'A session beer is light enough in alcohol to have another. A sipping beer is stronger and warmer, so it is best taken slowly.',
        lowLabel: 'Room for another',
        highLabel: 'Take it slowly',
        note: 'ABV is the share of the drink that is alcohol. Session beers usually sit at about 5% or lower.',
        available: true,
    },
    {
        term: 'Dry or sweet',
        definition:
            'This is how a beer finishes. Yeast turns malt sugar into alcohol, and the more sugar it leaves behind, the sweeter the last sip.',
        lowLabel: 'Crisp',
        highLabel: 'Sweet',
        note: 'Brewers compare the sugar before and after fermentation. We do not record those readings yet.',
        available: false,
    },
    {
        term: 'Light or full bodied',
        definition:
            'Body is the weight of a beer on your tongue. Proteins, unfermented sugars and alcohol all add to it, so a modest oatmeal stout can feel rich.',
        lowLabel: 'Thin and brisk',
        highLabel: 'Thick and silky',
        note: 'You judge it as you drink. We do not collect tasting ratings yet.',
        available: false,
    },
];
