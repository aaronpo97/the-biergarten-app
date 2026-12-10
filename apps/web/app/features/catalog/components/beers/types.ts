/**
 * A beer as the list components show it. `srm` and `avgRating` are null when the beer has no
 * recorded colour or rating; `family`, `addedDaysAgo` and `weeklyCheckIns` are absent when no
 * source provides them (see BEER_HANDOFF.md).
 */
export interface BeerListItem {
    id: string;
    name: string;
    brewery: string;
    style: string;
    family?: string;
    abv: number;
    ibu: number;
    srm: number | null;
    avgRating: number | null;
    ratingCount: number;
    addedDaysAgo?: number;
    weeklyCheckIns?: number;
}

/** A small beer card that links to another beer. `srm` is null when no colour is recorded. */
export interface RelatedBeer {
    id: string;
    name: string;
    style: string;
    abv: number;
    srm: number | null;
}

/** A small beer card that links to another beer. `srm` is null when no colour is recorded. */
export interface RelatedBeer {
    id: string;
    name: string;
    style: string;
    abv: number;
    srm: number | null;
}

export type SortKey = 'rated' | 'checkins' | 'trending' | 'newest' | 'abv' | 'ibu' | 'name';

export const SORTS: Record<SortKey, string> = {
    rated: 'Highest rated',
    checkins: 'Most rated',
    trending: 'Trending',
    newest: 'Newest',
    abv: 'ABV, high to low',
    ibu: 'IBU, high to low',
    name: 'Name, A to Z',
};

/** The typical ABV, IBU and SRM ranges of a beer style. */
export interface BeerStyleProfile {
    family: string;
    abvRange: [number, number];
    ibuRange: [number, number];
    srmRange: [number, number];
}

/** Taste scores from 0 to 10. */
export interface TasteProfile {
    bitterness: number;
    sweetness: number;
    body: number;
    roast: number;
    acidity: number;
}

export interface BeerIngredient {
    label: string;
    value: string;
}

export interface BeerComment {
    id: string;
    user: string;
    userAccountId?: string;
    initials: string;
    time: string;
    text: string;
}

export interface BeerCheckIn {
    id: string;
    user: string;
    initials: string;
    rating: number;
    time: string;
    format: string;
    venue: string;
    note?: string;
}

export interface BeerVenue {
    name: string;
    distance: string;
    formats: string[];
}
