// SRM (Standard Reference Method) is the brewing industry's beer colour scale,
// 1 (pale straw) to 40 (opaque black). Hex values: homebrewing.org/pages/srm-beer-color-scale.
// Names: twobeerdudes.com/beer/srm.
//
// Fixed regardless of theme: a style's colour is a property of the beer, not of
// the active theme.

const SRM_HEX = [
    '#FFE699', // 1
    '#FFD878',
    '#FFCA5A',
    '#FFBF42',
    '#FBB123',
    '#F8A600',
    '#F39C00',
    '#EA8F00',
    '#E58500',
    '#DE7C00', // 10
    '#D77200',
    '#CF6900',
    '#CB6200',
    '#C35900',
    '#BB5100',
    '#B54C00',
    '#B04500',
    '#A63E00',
    '#A13700',
    '#9B3200', // 20
    '#952D00',
    '#8E2900',
    '#882300',
    '#821E00',
    '#7B1A00',
    '#771900',
    '#701400',
    '#6A0E00',
    '#660D00',
    '#5E0B00', // 30
    '#5A0A02',
    '#600903',
    '#520907',
    '#4C0505',
    '#470606',
    '#440607',
    '#3F0708',
    '#3B0607',
    '#3A070B',
    '#36080A', // 40
];

export const MAX_SRM = SRM_HEX.length;

export const srmHex = (srm: number): string => {
    const index = Math.round(Math.min(Math.max(srm, 1), MAX_SRM)) - 1;
    return SRM_HEX[index];
};

const SRM_NAMES: [number, string][] = [
    [2, 'Pale straw'],
    [3, 'Straw'],
    [4, 'Pale gold'],
    [6, 'Deep gold'],
    [9, 'Pale amber'],
    [12, 'Medium amber'],
    [15, 'Deep amber'],
    [18, 'Amber-brown'],
    [20, 'Brown'],
    [24, 'Ruby brown'],
    [30, 'Deep brown'],
    [MAX_SRM, 'Black'],
];

export const srmName = (srm: number): string =>
    SRM_NAMES.find(([ceiling]) => srm <= ceiling)?.[1] ?? 'Black';

export const srmGradient = (minSrm: number, maxSrm: number): string =>
    `linear-gradient(to right, ${srmHex(minSrm)}, ${srmHex(maxSrm)})`;

export const COLOUR_BANDS = [
    { id: 'pale', label: 'Straw to gold', max: 6 },
    { id: 'amber', label: 'Gold to amber', max: 14 },
    { id: 'brown', label: 'Amber to brown', max: 25 },
    { id: 'dark', label: 'Brown to black', max: MAX_SRM },
] as const;

export type ColourBandId = (typeof COLOUR_BANDS)[number]['id'];

export const colourBandFor = (minSrm: number, maxSrm: number): ColourBandId => {
    const midpoint = (minSrm + maxSrm) / 2;
    return (COLOUR_BANDS.find((band) => midpoint <= band.max) ?? COLOUR_BANDS[3]).id;
};
