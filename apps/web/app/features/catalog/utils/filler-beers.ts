// Filler data for the beer pages.
// The Beers API serves the name, brewery, style, ABV, IBU, description and poster of each beer.
// It has no colour, rating, check-in, tasting-note, comment, availability or venue data yet.
// This file supplies those values so that the pages show their full design.
// The values come from the beer ID, so each beer shows the same filler on every load.
// BEER_HANDOFF.md lists each filler field and the backend work that replaces it.

import type {
    BeerCheckIn,
    BeerComment,
    BeerIngredient,
    BeerStyleProfile,
    BeerVenue,
    RelatedBeer,
    TasteProfile,
} from '../components/beers/types';

export const STYLE_PROFILES: Record<string, BeerStyleProfile> = {
    'American IPA': {
        family: 'India Pale Ale',
        abvRange: [5.5, 7.5],
        ibuRange: [40, 70],
        srmRange: [6, 14],
    },
    'Imperial Stout': {
        family: 'Stout',
        abvRange: [8, 12],
        ibuRange: [50, 90],
        srmRange: [30, 40],
    },
    'Czech Pale Lager': {
        family: 'Pale Lager',
        abvRange: [4.2, 5.8],
        ibuRange: [20, 35],
        srmRange: [3, 6],
    },
    'Fruited Gose': {
        family: 'Sour',
        abvRange: [4, 5.5],
        ibuRange: [4, 12],
        srmRange: [3, 6],
    },
    'Blonde Ale': {
        family: 'Pale Ale',
        abvRange: [3.8, 5.5],
        ibuRange: [15, 28],
        srmRange: [5, 10],
    },
    'Hazy IPA': {
        family: 'India Pale Ale',
        abvRange: [6.0, 9.0],
        ibuRange: [25, 60],
        srmRange: [5, 10],
    },
    'Session IPA': {
        family: 'India Pale Ale',
        abvRange: [3.7, 5.0],
        ibuRange: [40, 55],
        srmRange: [5, 10],
    },
    'Robust Porter': {
        family: 'Porter',
        abvRange: [5.1, 6.6],
        ibuRange: [25, 50],
        srmRange: [30, 40],
    },
    'Brown Ale': {
        family: 'Brown Ale',
        abvRange: [4.3, 6.2],
        ibuRange: [20, 40],
        srmRange: [18, 30],
    },
    'Foreign Extra Stout': {
        family: 'Stout',
        abvRange: [6.3, 8.0],
        ibuRange: [50, 70],
        srmRange: [30, 40],
    },
    Dunkel: {
        family: 'Dark Lager',
        abvRange: [4.5, 5.6],
        ibuRange: [18, 28],
        srmRange: [18, 30],
    },
    'German Pils': {
        family: 'Pale Lager',
        abvRange: [4.4, 5.2],
        ibuRange: [22, 40],
        srmRange: [2, 5],
    },
    Gose: {
        family: 'Sour',
        abvRange: [4.2, 4.8],
        ibuRange: [5, 15],
        srmRange: [2, 5],
    },
    'Belgian Tripel': {
        family: 'Belgian Ale',
        abvRange: [7.5, 9.5],
        ibuRange: [20, 40],
        srmRange: [2, 5],
    },
};

// Most seeded styles have no entry above, so the family comes from a word in the style name.
// The first match wins, so the more specific patterns come first.
const FAMILY_PROFILES: [RegExp, BeerStyleProfile][] = [
    [
        /IPA/,
        { family: 'India Pale Ale', abvRange: [5.5, 7.5], ibuRange: [40, 70], srmRange: [6, 14] },
    ],
    [/stout/i, { family: 'Stout', abvRange: [4, 9], ibuRange: [25, 60], srmRange: [30, 40] }],
    [/porter/i, { family: 'Porter', abvRange: [4.5, 7], ibuRange: [20, 45], srmRange: [20, 35] }],
    [
        /gose|lambic|gueuze|faro|weisse|sour|wild|brett|flanders|oud bruin|lichtenhainer/i,
        { family: 'Sour', abvRange: [3, 7], ibuRange: [3, 15], srmRange: [3, 15] },
    ],
    [/bock/i, { family: 'Bock', abvRange: [6, 8], ibuRange: [20, 30], srmRange: [14, 22] }],
    [
        /wheat|weizen|wit|grodziskie/i,
        { family: 'Wheat Beer', abvRange: [4, 6], ibuRange: [8, 20], srmRange: [2, 8] },
    ],
    [
        /belgian|saison|tripel|dubbel|quadrupel|trappist|bière|grisette/i,
        { family: 'Belgian Ale', abvRange: [5, 10], ibuRange: [15, 35], srmRange: [4, 20] },
    ],
    [
        /schwarz|dunkel|dark lager|rauch/i,
        { family: 'Dark Lager', abvRange: [4.5, 5.5], ibuRange: [18, 30], srmRange: [17, 30] },
    ],
    [
        /lager|pils|helles|keller|fest|märzen|kölsch|altbier|california|kentucky/i,
        { family: 'Lager', abvRange: [4.2, 5.8], ibuRange: [15, 35], srmRange: [2, 12] },
    ],
    [
        /barleywine|old ale|wee heavy|strong|winter warmer/i,
        { family: 'Strong Ale', abvRange: [7, 11], ibuRange: [30, 80], srmRange: [10, 28] },
    ],
    [
        /brown|mild|scottish|red|amber/i,
        { family: 'Amber & Brown Ale', abvRange: [3, 6], ibuRange: [15, 35], srmRange: [10, 22] },
    ],
    [
        /bitter|pale ale|blonde|cream/i,
        { family: 'Pale Ale', abvRange: [4, 6], ibuRange: [15, 40], srmRange: [4, 12] },
    ],
];

const FALLBACK_STYLE_PROFILE: BeerStyleProfile = {
    family: 'Speciality',
    abvRange: [4, 8],
    ibuRange: [10, 40],
    srmRange: [4, 20],
};

/** The filler typical ranges and family of a style. Every style gets a profile. */
export const getStyleProfile = (style: string): BeerStyleProfile =>
    STYLE_PROFILES[style] ??
    FAMILY_PROFILES.find(([pattern]) => pattern.test(style))?.[1] ??
    FALLBACK_STYLE_PROFILE;

export const getBeerFamily = (style: string): string => getStyleProfile(style).family;

const BREWERY_PLACES: Record<string, string> = {
    'Cascade Hollow Brewing': 'Portland, Oregon',
    'Cassis & Coal': 'Bristol, England',
    'Foggy Bottom Brewhouse': 'Pilsen, Czechia',
    'Rail Spur Brewing': 'Bamberg, Germany',
};

export const getBreweryPlace = (brewery: string): string => BREWERY_PLACES[brewery] ?? '';

export interface FillerBeerBase {
    id: string;
    name: string;
    brewery: string;
    style: string; // key into STYLE_PROFILES
    abv: number;
    ibu: number;
    srm: number;
    avgRating: number;
    ratingCount: number;
    addedDaysAgo: number;
    weeklyCheckIns: number;
}

export interface FillerBeerFull extends FillerBeerBase {
    richness: 'full';
    description: string;
    postedBy: string;
    postedDaysAgo: number;
    updatedLabel: string;
    taste: TasteProfile;
    aroma: string[];
    flavour: string[];
    finish: string[];
    ingredients: BeerIngredient[];
    availabilityType: string;
    availabilityFormats: string[];
    ratingHistogram: [number, number, number, number, number]; // 5-star..1-star counts
    comments: BeerComment[];
    activity: BeerCheckIn[];
    moreFromBrewery: RelatedBeer[];
    similarBeers: RelatedBeer[];
    venues: BeerVenue[];
}

export interface FillerBeerLean extends FillerBeerBase {
    richness: 'lean';
}

export type FillerBeer = FillerBeerFull | FillerBeerLean;

export const isFullBeer = (beer: FillerBeer): beer is FillerBeerFull => beer.richness === 'full';

export const FILLER_BEERS: FillerBeer[] = [
    {
        id: 'switchyard',
        richness: 'full',
        name: 'Switchyard',
        brewery: 'Cascade Hollow Brewing',
        style: 'American IPA',
        abv: 6.8,
        ibu: 62,
        srm: 7,
        avgRating: 3.7,
        ratingCount: 96,
        addedDaysAgo: 41,
        weeklyCheckIns: 48,
        description:
            'A clear, copper-gold West Coast IPA built on Simcoe and Centennial. Grapefruit pith and pine up front, a dry biscuit middle and a bitterness that clears quickly.',
        postedBy: 'Marta Okafor',
        postedDaysAgo: 41,
        updatedLabel: '6 days ago',
        taste: { bitterness: 8, sweetness: 3, body: 4, roast: 0, acidity: 2 },
        aroma: ['Grapefruit', 'Pine resin', 'Orange peel'],
        flavour: ['Citrus pith', 'Biscuit', 'Dank'],
        finish: ['Dry', 'Lingering bitter'],
        ingredients: [
            { label: 'Malt', value: 'Pale 2-row, Munich, Carapils' },
            { label: 'Hops', value: 'Simcoe, Centennial, Citra' },
            { label: 'Yeast', value: 'California ale' },
            { label: 'Original gravity', value: '1.064 (15.6 °P)' },
        ],
        availabilityType: 'Year-round',
        availabilityFormats: ['Draught', '473 ml can'],
        ratingHistogram: [18, 41, 26, 8, 3],
        comments: [
            {
                id: 'c1',
                user: 'Dev Sharma',
                initials: 'DS',
                time: '2 days ago',
                text: 'Properly bitter without being harsh. Best on draught, the can is a touch softer.',
            },
            {
                id: 'c2',
                user: 'Ines Alvarez',
                initials: 'IA',
                time: '1 week ago',
                text: 'Reminds me of the old Cascade Hollow pale, just louder. Excellent with fried chicken.',
            },
        ],
        activity: [
            {
                id: 'a1',
                user: 'Dev Sharma',
                initials: 'DS',
                rating: 4.5,
                time: '2 days ago',
                format: 'Draught',
                venue: 'The Rusty Spoon',
            },
            {
                id: 'a2',
                user: 'Priya Nair',
                initials: 'PN',
                rating: 4,
                time: '4 days ago',
                format: 'Can',
                venue: 'Home',
            },
            {
                id: 'a3',
                user: 'Tom Becker',
                initials: 'TB',
                rating: 3.5,
                time: '1 week ago',
                format: 'Draught',
                venue: 'Alder Street Taproom',
            },
        ],
        moreFromBrewery: [
            { id: 'hollow-light', name: 'Hollow Light', style: 'Blonde Ale', abv: 4.2, srm: 4 },
            { id: 'cold-frame', name: 'Cold Frame', style: 'American IPA', abv: 6.5, srm: 8 },
            { id: 'low-tide', name: 'Low Tide', style: 'Session IPA', abv: 3.9, srm: 5 },
        ],
        similarBeers: [
            { id: 'night-shift', name: 'Night Shift', style: 'Imperial Stout', abv: 9.2, srm: 38 },
            { id: 'cold-frame', name: 'Cold Frame', style: 'American IPA', abv: 6.5, srm: 8 },
            { id: 'fog-bank', name: 'Fog Bank', style: 'Hazy IPA', abv: 6.7, srm: 6 },
        ],
        venues: [
            { name: 'The Rusty Spoon', distance: '0.8 km', formats: ['On tap'] },
            { name: 'Alder Street Taproom', distance: '2.4 km', formats: ['On tap', 'Cans'] },
            { name: 'Northside Bottle Shop', distance: '3.1 km', formats: ['Cans'] },
        ],
    },
    {
        id: 'night-shift',
        richness: 'full',
        name: 'Night Shift',
        brewery: 'Cassis & Coal',
        style: 'Imperial Stout',
        abv: 9.2,
        ibu: 55,
        srm: 38,
        avgRating: 4.0,
        ratingCount: 47,
        addedDaysAgo: 12,
        weeklyCheckIns: 61,
        description:
            'Opaque and glossy, with cocoa nib, espresso and dark cherry over a long molasses finish. Brewed in January and aged four months on oak.',
        postedBy: 'Aaron Pohl',
        postedDaysAgo: 12,
        updatedLabel: '3 days ago',
        taste: { bitterness: 6, sweetness: 7, body: 9, roast: 9, acidity: 2 },
        aroma: ['Espresso', 'Dark chocolate', 'Vanilla'],
        flavour: ['Cocoa nib', 'Dark cherry', 'Molasses'],
        finish: ['Warming', 'Long'],
        ingredients: [
            { label: 'Malt', value: 'Maris Otter, Chocolate, Roasted barley' },
            { label: 'Hops', value: 'Magnum, East Kent Goldings' },
            { label: 'Yeast', value: 'English ale' },
            { label: 'Original gravity', value: '1.092 (22 °P)' },
        ],
        availabilityType: 'Seasonal, October to February',
        availabilityFormats: ['440 ml can', '750 ml bottle'],
        ratingHistogram: [14, 22, 9, 2, 0],
        comments: [
            {
                id: 'c1',
                user: 'Priya Nair',
                initials: 'PN',
                time: '5 days ago',
                text: 'Cellar a bottle for a year. It is already lovely and clearly improving.',
            },
        ],
        activity: [
            {
                id: 'a1',
                user: 'Priya Nair',
                initials: 'PN',
                rating: 5,
                time: '5 days ago',
                format: 'Bottle',
                venue: 'Home',
            },
            {
                id: 'a2',
                user: 'Tom Becker',
                initials: 'TB',
                rating: 4.5,
                time: '6 days ago',
                format: 'Can',
                venue: 'Home',
            },
        ],
        moreFromBrewery: [
            { id: 'ember-brown', name: 'Ember Brown', style: 'Brown Ale', abv: 5.1, srm: 22 },
            {
                id: 'black-hours',
                name: 'Black Hours',
                style: 'Foreign Extra Stout',
                abv: 7.4,
                srm: 39,
            },
        ],
        similarBeers: [
            { id: 'switchyard', name: 'Switchyard', style: 'American IPA', abv: 6.8, srm: 7 },
            {
                id: 'black-hours',
                name: 'Black Hours',
                style: 'Foreign Extra Stout',
                abv: 7.4,
                srm: 39,
            },
        ],
        venues: [
            { name: 'Tidewater Beer Hall', distance: '1.2 km', formats: ['Bottles'] },
            { name: 'Northside Bottle Shop', distance: '3.1 km', formats: ['Cans', 'Bottles'] },
        ],
    },
    {
        id: 'yard-lamp',
        richness: 'full',
        name: 'Yard Lamp',
        brewery: 'Foggy Bottom Brewhouse',
        style: 'Czech Pale Lager',
        abv: 4.9,
        ibu: 32,
        srm: 4,
        avgRating: 4.1,
        ratingCount: 89,
        addedDaysAgo: 88,
        weeklyCheckIns: 22,
        description:
            'Decoction-mashed, Saaz-hopped and lagered for eight weeks. Soft bread crust, a hay-like hop note and a clean, quick finish.',
        postedBy: 'Ines Alvarez',
        postedDaysAgo: 88,
        updatedLabel: '3 weeks ago',
        taste: { bitterness: 5, sweetness: 4, body: 3, roast: 0, acidity: 1 },
        aroma: ['Fresh bread', 'Hay', 'Floral'],
        flavour: ['Bread crust', 'Honey', 'Spicy Saaz'],
        finish: ['Crisp', 'Clean'],
        ingredients: [
            { label: 'Malt', value: 'Bohemian pilsner' },
            { label: 'Hops', value: 'Saaz' },
            { label: 'Yeast', value: 'Lager' },
            { label: 'Original gravity', value: '1.047 (11.7 °P)' },
        ],
        availabilityType: 'Year-round',
        availabilityFormats: ['Draught', '500 ml bottle'],
        ratingHistogram: [31, 38, 15, 4, 1],
        comments: [],
        activity: [
            {
                id: 'a1',
                user: 'Dev Sharma',
                initials: 'DS',
                rating: 4,
                time: '3 days ago',
                format: 'Draught',
                venue: 'The Rusty Spoon',
            },
        ],
        moreFromBrewery: [
            { id: 'fog-bank', name: 'Fog Bank', style: 'Hazy IPA', abv: 6.7, srm: 6 },
            { id: 'brick-kiln', name: 'Brick Kiln', style: 'Dunkel', abv: 5.0, srm: 19 },
        ],
        similarBeers: [
            { id: 'switchyard', name: 'Switchyard', style: 'American IPA', abv: 6.8, srm: 7 },
            { id: 'pale-yard', name: 'Pale Yard', style: 'German Pils', abv: 5.0, srm: 3 },
        ],
        venues: [
            { name: 'The Rusty Spoon', distance: '0.8 km', formats: ['On tap'] },
            { name: 'Tidewater Beer Hall', distance: '1.2 km', formats: ['On tap', 'Bottles'] },
        ],
    },
    {
        id: 'orchard-weather',
        richness: 'full',
        name: 'Orchard Weather',
        brewery: 'Rail Spur Brewing',
        style: 'Fruited Gose',
        abv: 4.4,
        ibu: 8,
        srm: 5,
        avgRating: 0,
        ratingCount: 0,
        addedDaysAgo: 5,
        weeklyCheckIns: 35,
        description:
            'A salted, coriander-spiced gose conditioned on tart cherries and apricots. Bright, juicy and low in alcohol, with a mineral edge.',
        postedBy: 'Tom Becker',
        postedDaysAgo: 5,
        updatedLabel: 'Yesterday',
        taste: { bitterness: 1, sweetness: 4, body: 2, roast: 0, acidity: 8 },
        aroma: ['Apricot', 'Cherry skin', 'Lemon'],
        flavour: ['Tart fruit', 'Sea salt', 'Coriander'],
        finish: ['Tart', 'Mineral'],
        ingredients: [
            { label: 'Malt', value: 'Pilsner, Wheat' },
            { label: 'Hops', value: 'Hallertau (minimal)' },
            { label: 'Yeast', value: 'Lactobacillus, German ale' },
            { label: 'Fruit', value: 'Montmorency cherry, Apricot' },
        ],
        availabilityType: 'Limited release',
        availabilityFormats: ['355 ml can'],
        ratingHistogram: [0, 0, 0, 0, 0],
        comments: [],
        activity: [],
        moreFromBrewery: [
            { id: 'spur-line', name: 'Spur Line', style: 'Hazy IPA', abv: 6.2, srm: 5 },
        ],
        similarBeers: [{ id: 'salt-fog', name: 'Salt Fog', style: 'Gose', abv: 4.6, srm: 4 }],
        venues: [],
    },
    {
        id: 'hollow-light',
        richness: 'lean',
        name: 'Hollow Light',
        brewery: 'Cascade Hollow Brewing',
        style: 'Blonde Ale',
        abv: 4.2,
        ibu: 18,
        srm: 4,
        avgRating: 3.8,
        ratingCount: 64,
        addedDaysAgo: 120,
        weeklyCheckIns: 14,
    },
    {
        id: 'spur-line',
        richness: 'lean',
        name: 'Spur Line',
        brewery: 'Rail Spur Brewing',
        style: 'Hazy IPA',
        abv: 6.2,
        ibu: 35,
        srm: 5,
        avgRating: 4.2,
        ratingCount: 212,
        addedDaysAgo: 30,
        weeklyCheckIns: 57,
    },
    {
        id: 'cold-frame',
        richness: 'lean',
        name: 'Cold Frame',
        brewery: 'Cascade Hollow Brewing',
        style: 'American IPA',
        abv: 6.5,
        ibu: 58,
        srm: 8,
        avgRating: 4.0,
        ratingCount: 98,
        addedDaysAgo: 200,
        weeklyCheckIns: 20,
    },
    {
        id: 'fog-bank',
        richness: 'lean',
        name: 'Fog Bank',
        brewery: 'Foggy Bottom Brewhouse',
        style: 'Hazy IPA',
        abv: 6.7,
        ibu: 40,
        srm: 6,
        avgRating: 4.1,
        ratingCount: 140,
        addedDaysAgo: 18,
        weeklyCheckIns: 44,
    },
    {
        id: 'low-tide',
        richness: 'lean',
        name: 'Low Tide',
        brewery: 'Cascade Hollow Brewing',
        style: 'Session IPA',
        abv: 3.9,
        ibu: 38,
        srm: 5,
        avgRating: 3.6,
        ratingCount: 70,
        addedDaysAgo: 9,
        weeklyCheckIns: 38,
    },
    {
        id: 'pit-stop-porter',
        richness: 'lean',
        name: 'Pit Stop Porter',
        brewery: 'Rail Spur Brewing',
        style: 'Robust Porter',
        abv: 5.8,
        ibu: 38,
        srm: 30,
        avgRating: 4.0,
        ratingCount: 77,
        addedDaysAgo: 95,
        weeklyCheckIns: 12,
    },
    {
        id: 'ember-brown',
        richness: 'lean',
        name: 'Ember Brown',
        brewery: 'Cassis & Coal',
        style: 'Brown Ale',
        abv: 5.1,
        ibu: 24,
        srm: 22,
        avgRating: 3.7,
        ratingCount: 51,
        addedDaysAgo: 150,
        weeklyCheckIns: 9,
    },
    {
        id: 'black-hours',
        richness: 'lean',
        name: 'Black Hours',
        brewery: 'Cassis & Coal',
        style: 'Foreign Extra Stout',
        abv: 7.4,
        ibu: 45,
        srm: 39,
        avgRating: 4.3,
        ratingCount: 120,
        addedDaysAgo: 60,
        weeklyCheckIns: 30,
    },
    {
        id: 'brick-kiln',
        richness: 'lean',
        name: 'Brick Kiln',
        brewery: 'Foggy Bottom Brewhouse',
        style: 'Dunkel',
        abv: 5.0,
        ibu: 22,
        srm: 19,
        avgRating: 3.9,
        ratingCount: 43,
        addedDaysAgo: 210,
        weeklyCheckIns: 8,
    },
    {
        id: 'pale-yard',
        richness: 'lean',
        name: 'Pale Yard',
        brewery: 'Foggy Bottom Brewhouse',
        style: 'German Pils',
        abv: 5.0,
        ibu: 33,
        srm: 3,
        avgRating: 4.0,
        ratingCount: 88,
        addedDaysAgo: 140,
        weeklyCheckIns: 16,
    },
    {
        id: 'salt-fog',
        richness: 'lean',
        name: 'Salt Fog',
        brewery: 'Rail Spur Brewing',
        style: 'Gose',
        abv: 4.6,
        ibu: 6,
        srm: 4,
        avgRating: 3.9,
        ratingCount: 39,
        addedDaysAgo: 22,
        weeklyCheckIns: 25,
    },
    {
        id: 'cellar-door',
        richness: 'lean',
        name: 'Cellar Door',
        brewery: 'Cassis & Coal',
        style: 'Belgian Tripel',
        abv: 9.0,
        ibu: 28,
        srm: 6,
        avgRating: 4.4,
        ratingCount: 66,
        addedDaysAgo: 75,
        weeklyCheckIns: 11,
    },
];

// FNV-1a: a small, stable hash, so that one beer ID always gives the same filler.
const hashOf = (text: string): number => {
    let hash = 2166136261;
    for (let i = 0; i < text.length; i++) {
        hash ^= text.charCodeAt(i);
        hash = Math.imul(hash, 16777619);
    }
    return hash >>> 0;
};

/** A stable number between `min` and `max` for this beer and this field. */
const between = (beerId: string, field: string, min: number, max: number): number =>
    min + ((hashOf(`${beerId}:${field}`) % 1001) / 1000) * (max - min);

type Histogram = [number, number, number, number, number];

// Only full filler beers with ratings serve as templates, so every average has a rating to use.
const FULL_TEMPLATES = FILLER_BEERS.filter(isFullBeer).filter((beer) =>
    beer.ratingHistogram.some((count) => count > 0),
);

// Comments and check-ins come from one pool, so every beer gets some. The template ID prefix
// keeps each item ID unique.
const COMMENT_POOL: BeerComment[] = FILLER_BEERS.filter(isFullBeer).flatMap((beer) =>
    beer.comments.map((comment) => ({ ...comment, id: `${beer.id}-${comment.id}` })),
);
const CHECK_IN_POOL: BeerCheckIn[] = FILLER_BEERS.filter(isFullBeer).flatMap((beer) =>
    beer.activity.map((checkIn) => ({ ...checkIn, id: `${beer.id}-${checkIn.id}` })),
);

/** A stable selection of `count` items from `pool`, starting at a place set by the beer ID. */
const pickFrom = <T>(pool: T[], beerId: string, field: string, count: number): T[] => {
    const start = hashOf(`${beerId}:${field}`) % pool.length;
    return Array.from(
        { length: Math.min(count, pool.length) },
        (_, i) => pool[(start + i) % pool.length]!,
    );
};

const templateFor = (beerId: string): FillerBeerFull =>
    FULL_TEMPLATES[hashOf(beerId) % FULL_TEMPLATES.length]!;

/** Scales the template's 5-star to 1-star counts so that they add up to `total`. */
const scaleHistogram = (template: Histogram, total: number): Histogram => {
    const templateTotal = template.reduce((sum, count) => sum + count, 0);
    const scaled = template.map((count) =>
        Math.floor((count / templateTotal) * total),
    ) as Histogram;
    const largest = scaled.indexOf(Math.max(...scaled));
    scaled[largest]! += total - scaled.reduce((sum, count) => sum + count, 0);
    return scaled;
};

const averageOf = (histogram: Histogram): number => {
    const total = histogram.reduce((sum, count) => sum + count, 0);
    if (total === 0) return 0;
    const stars = histogram.reduce((sum, count, i) => sum + count * (5 - i), 0);
    return Math.round((stars / total) * 10) / 10;
};

/** The filler list values of one beer: family, colour, ratings and check-ins. */
export interface FillerBeerStats {
    family: string;
    srm: number;
    avgRating: number;
    ratingCount: number;
    ratingHistogram: Histogram;
    weeklyCheckIns: number;
}

export const getFillerStats = (beerId: string, style: string): FillerBeerStats => {
    const profile = getStyleProfile(style);
    const ratingCount = Math.round(between(beerId, 'ratings', 4, 160));
    const ratingHistogram = scaleHistogram(templateFor(beerId).ratingHistogram, ratingCount);
    return {
        family: profile.family,
        srm: Math.round(between(beerId, 'srm', profile.srmRange[0], profile.srmRange[1])),
        avgRating: averageOf(ratingHistogram),
        ratingCount,
        ratingHistogram,
        weeklyCheckIns: Math.round(between(beerId, 'weekly', 0, Math.min(60, ratingCount))),
    };
};

/** The filler detail-page content of one beer, copied from one of the full filler beers. */
export interface FillerBeerDetail {
    taste: TasteProfile;
    aroma: string[];
    flavour: string[];
    finish: string[];
    ingredients: BeerIngredient[];
    availabilityType: string;
    availabilityFormats: string[];
    comments: BeerComment[];
    activity: BeerCheckIn[];
    venues: BeerVenue[];
}

export const getFillerDetail = (beerId: string): FillerBeerDetail => {
    const template = templateFor(beerId);
    return {
        taste: template.taste,
        aroma: template.aroma,
        flavour: template.flavour,
        finish: template.finish,
        ingredients: template.ingredients,
        availabilityType: template.availabilityType,
        availabilityFormats: template.availabilityFormats,
        comments: pickFrom(COMMENT_POOL, beerId, 'comments', 1 + (hashOf(beerId) % 3)),
        activity: pickFrom(CHECK_IN_POOL, beerId, 'activity', 2 + (hashOf(beerId) % 3)),
        venues: template.venues,
    };
};
