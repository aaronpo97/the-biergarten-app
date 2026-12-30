// see USER_PROFILE_HANDOFF.md — filler data pending backend support for
// activity feeds and the brewery/rating counts.

export interface FillerProfileMeta {
    bio: string;
    breweriesVisited: number;
    ratingsGiven: number;
}

export const FILLER_PROFILE_META: FillerProfileMeta = {
    bio: 'Homebrewer turned hop enthusiast. Chasing the best stout in the Midwest, one taproom at a time. 🍺',
    breweriesVisited: 37,
    ratingsGiven: 112,
};

export interface FillerActivity {
    id: string;
    verb: string;
    target: string;
    rating?: number;
    comment?: string;
    time: string;
}

export const FILLER_ACTIVITY: FillerActivity[] = [
    {
        id: '1',
        verb: 'Rated',
        target: 'Fremont Brewing — Interurban IPA',
        rating: 5,
        time: '2 hours ago',
    },
    {
        id: '2',
        verb: 'Liked',
        target: 'Stormbreaker Brewing',
        time: '1 day ago',
    },
    {
        id: '3',
        verb: 'Commented on',
        target: 'Great Notion — Blueberry Muffin',
        comment: "Best fruited stout I've had this year, worth the line.",
        time: '3 days ago',
    },
    {
        id: '4',
        verb: 'Rated',
        target: 'Baerlic Brewing Co.',
        rating: 4,
        time: '5 days ago',
    },
    {
        id: '5',
        verb: 'Liked',
        target: 'Ecliptic Brewing — Phase Shift IPA',
        time: '1 week ago',
    },
];

export interface FillerLiked {
    id: string;
    name: string;
    meta: string;
    rating: number;
}

export const FILLER_LIKED: FillerLiked[] = [
    { id: '1', name: 'Interurban IPA', meta: 'Fremont Brewing', rating: 5 },
    { id: '2', name: 'Blueberry Muffin', meta: 'Great Notion Brewing', rating: 5 },
    { id: '3', name: 'Phase Shift IPA', meta: 'Ecliptic Brewing', rating: 4 },
    { id: '4', name: 'Snapshot Wheat', meta: 'Deschutes Brewery', rating: 4 },
];
