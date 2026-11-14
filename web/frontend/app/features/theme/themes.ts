export type ThemeName =
    'biergarten-lager' | 'biergarten-stout' | 'biergarten-cassis' | 'biergarten-weizen';

export interface ThemeOption {
    value: ThemeName;
    label: string;
    /** Used where the segmented control is narrow, such as the landing page. */
    shortLabel: string;
    /** A compact mood descriptor for theme pickers. */
    shortVibe: string;
    vibe: string;
    /** CSS `background` value for the swatch shown in theme pickers. */
    swatch: string;
}

export const defaultThemeName: ThemeName = 'biergarten-lager';
export const themeCookieName = 'biergarten-theme';

export const biergartenThemes: ThemeOption[] = [
    {
        value: 'biergarten-lager',
        label: 'Biergarten Lager',
        shortLabel: 'Lager',
        shortVibe: 'Muted parchment',
        vibe: 'Muted parchment, mellow amber, daytime beer garden',
        swatch: 'linear-gradient(135deg, #f5c451 0%, #a96728 100%)',
    },
    {
        value: 'biergarten-stout',
        label: 'Biergarten Stout',
        shortLabel: 'Stout',
        shortVibe: 'Charred barrel',
        vibe: 'Charred barrel, deep roast, cozy evening cellar',
        swatch: 'linear-gradient(135deg, #d69b45 0%, #382116 100%)',
    },
    {
        value: 'biergarten-cassis',
        label: 'Biergarten Cassis',
        shortLabel: 'Cassis',
        shortVibe: 'Blackberry barrel',
        vibe: 'Blackberry barrel, sour berry dark, vivid night market',
        swatch: 'linear-gradient(135deg, #c777b9 0%, #4c214e 100%)',
    },
    {
        value: 'biergarten-weizen',
        label: 'Biergarten Weizen',
        shortLabel: 'Weizen',
        shortVibe: 'Bright spring',
        vibe: 'Ultra-light young barley, green undertone, bright spring afternoon',
        swatch: 'linear-gradient(135deg, #f7e6a5 0%, #82a85d 100%)',
    },
];

export const isBiergartenTheme = (value: string | null | undefined): value is ThemeName => {
    return biergartenThemes.some((theme) => theme.value === value);
};

export const parseThemeCookie = (cookieHeader: string | null): ThemeName => {
    const match = cookieHeader?.match(new RegExp(`(?:^|; )${themeCookieName}=([^;]*)`));
    const value = match ? decodeURIComponent(match[1]) : null;
    return isBiergartenTheme(value) ? value : defaultThemeName;
};
