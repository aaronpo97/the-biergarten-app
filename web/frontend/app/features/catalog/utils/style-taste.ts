import type { FillerBeerStyle } from './filler-beer-styles';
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
        readout: `${style.minSrm}–${style.maxSrm} SRM`,
    },
    {
        id: 'bitterness',
        label: 'Bitterness',
        lowLabel: 'Malty',
        highLabel: 'Hoppy',
        value: percentOf(midpoint(style.minIbu, style.maxIbu), MAX_IBU),
        readout: `${style.minIbu}–${style.maxIbu} IBU`,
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
    definition: string;
    measuredBy: string;
    available: boolean;
}

export const TASTE_GLOSSARY: GlossaryEntry[] = [
    {
        term: 'Pale or black',
        definition:
            'How dark the beer looks in the glass. Colour comes from how far the malt was kilned or roasted, so it tracks with roasted flavours like bread crust, chocolate and coffee. It says nothing about how strong a beer is, and nothing about how heavy it feels to drink.',
        measuredBy:
            'The SRM scale, from 1 for pale straw to 40 for opaque black. Each style sits in a range rather than at one value.',
        available: true,
    },
    {
        term: 'Malty or hoppy',
        definition:
            'Which side of the beer leads. Malt brings bread, caramel and toast; hops bring bitterness plus citrus, pine or floral aromas. Most styles are defined by where they balance between the two.',
        measuredBy:
            'IBU, the count of bittering compounds dissolved in the beer. It measures the bitterness hops contribute, not their aroma, which is why two beers can share an IBU figure and smell nothing alike.',
        available: true,
    },
    {
        term: 'Sessionable or sipping',
        definition:
            'Whether you can have a few over an evening or want one glass and time to drink it. Strength also changes texture: alcohol carries sweetness and warmth, so stronger beers tend to taste fuller.',
        measuredBy: 'ABV, the percentage of the beer that is alcohol by volume.',
        available: true,
    },
    {
        term: 'Dry or sweet',
        definition:
            'How much sugar the yeast left behind. A dry beer has fermented nearly all of its sugar away and finishes crisp or even tart; a sweet beer holds some back and finishes round. Dry and sweet are about the finish, not the aroma, so a beer can smell of fruit and still taste bone dry.',
        measuredBy:
            'The gap between a beer’s starting and final gravity. Nothing in the catalogue records either figure yet, so this axis is shown as unmeasured instead of guessed.',
        available: false,
    },
    {
        term: 'Light or full bodied',
        definition:
            'How much weight the beer has in the mouth, from thin and watery to thick and coating. Body comes mostly from unfermentable sugars and proteins, which is why an oatmeal stout feels heavier than a much stronger tripel.',
        measuredBy:
            'Judged by taste rather than calculated. It would need either a tasting-notes field or ratings from drinkers.',
        available: false,
    },
];
