import type { BeerListItem } from './types';

export type PresetId = 'session' | 'hoppy' | 'dark' | 'sour' | 'strong';

export const PRESETS: Record<PresetId, { label: string; test: (beer: BeerListItem) => boolean }> = {
    session: { label: 'Session', test: (beer) => beer.abv <= 4.5 },
    hoppy: { label: 'Hoppy', test: (beer) => beer.ibu >= 50 },
    dark: { label: 'Dark and roasty', test: (beer) => beer.srm !== null && beer.srm >= 20 },
    sour: { label: 'Sour and fruity', test: (beer) => beer.family === 'Sour' },
    strong: { label: 'Strong', test: (beer) => beer.abv >= 8 },
};
