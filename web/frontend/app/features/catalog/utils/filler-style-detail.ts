// Filler for the beers/breweries join on /beer-styles/:styleName - see
// BEER_STYLE_HANDOFF.md.

export interface FillerStyleBeer {
    id: string;
    name: string;
    breweryName: string;
    breweryId: string;
    abv: number;
    ibu: number;
}

export const FILLER_STYLE_BEERS: FillerStyleBeer[] = [
    {
        id: '1',
        name: 'Switchyard',
        breweryName: 'Cascade Hollow Brewing',
        breweryId: 'brewery-1',
        abv: 6.8,
        ibu: 62,
    },
    {
        id: '2',
        name: 'Yard Lamp',
        breweryName: 'Foggy Bottom Brewhouse',
        breweryId: 'brewery-2',
        abv: 4.9,
        ibu: 22,
    },
    {
        id: '3',
        name: 'Night Shift',
        breweryName: 'Cassis & Coal',
        breweryId: 'brewery-3',
        abv: 7.1,
        ibu: 45,
    },
    {
        id: '4',
        name: 'Kettle Row',
        breweryName: 'Rail Spur Brewing',
        breweryId: 'brewery-4',
        abv: 6.4,
        ibu: 35,
    },
];

export interface FillerStyleBrewery {
    id: string;
    name: string;
    regionLabel: string;
    beerCount: number;
}

export const FILLER_STYLE_BREWERIES: FillerStyleBrewery[] = [
    { id: 'brewery-1', name: 'Cascade Hollow Brewing', regionLabel: 'Portland, OR', beerCount: 6 },
    { id: 'brewery-2', name: 'Foggy Bottom Brewhouse', regionLabel: 'Portland, OR', beerCount: 4 },
    { id: 'brewery-3', name: 'Cassis & Coal', regionLabel: 'Burlington, VT', beerCount: 3 },
    { id: 'brewery-4', name: 'Rail Spur Brewing', regionLabel: 'Asheville, NC', beerCount: 2 },
];
