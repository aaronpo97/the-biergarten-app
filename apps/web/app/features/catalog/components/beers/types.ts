export interface BeerListItem {
    id: string;
    name: string;
    brewery: string;
    style: string;
    family: string;
    abv: number;
    ibu: number;
    srm: number;
    avgRating: number;
    ratingCount: number;
    addedDaysAgo: number;
    weeklyCheckIns: number;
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
