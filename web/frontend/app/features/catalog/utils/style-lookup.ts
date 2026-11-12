import {
    BEER_STYLE_FAMILIES,
    FILLER_BEER_STYLES,
    type BeerStyleFamily,
    type FillerBeerStyle,
} from './filler-beer-styles';

const BY_SLUG = new Map(FILLER_BEER_STYLES.map((style) => [style.slug, style]));

export const styleBySlug = (slug: string): FillerBeerStyle | null => BY_SLUG.get(slug) ?? null;

export const midSrm = (style: FillerBeerStyle): number => (style.minSrm + style.maxSrm) / 2;

export const stylesByFamily = (): { family: BeerStyleFamily; styles: FillerBeerStyle[] }[] =>
    BEER_STYLE_FAMILIES.map((family) => ({
        family,
        styles: FILLER_BEER_STYLES.filter((style) => style.family === family),
    }));

export const relatedStyles = (style: FillerBeerStyle, limit = 4): FillerBeerStyle[] => {
    const abvOf = (candidate: FillerBeerStyle) => (candidate.minAbv + candidate.maxAbv) / 2;
    const target = abvOf(style);

    return FILLER_BEER_STYLES.filter(
        (candidate) => candidate.family === style.family && candidate.slug !== style.slug,
    )
        .sort((a, b) => Math.abs(abvOf(a) - target) - Math.abs(abvOf(b) - target))
        .slice(0, limit);
};

export const formatAbvRange = (style: FillerBeerStyle): string =>
    `${style.minAbv.toFixed(1)}–${style.maxAbv.toFixed(1)}%`;

export const formatIbuRange = (style: FillerBeerStyle): string =>
    `${style.minIbu}–${style.maxIbu} IBU`;

export const formatSrmRange = (style: FillerBeerStyle): string =>
    `${style.minSrm}–${style.maxSrm} SRM`;
