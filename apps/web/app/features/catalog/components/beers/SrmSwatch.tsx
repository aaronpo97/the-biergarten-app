import { GlassHalf } from 'iconoir-react';
import { srmHex, srmName } from '../../utils/srm-colour';

interface SrmSwatchProps {
    /** Null when the beer has no recorded colour; the swatch then shows a neutral tile. */
    srm: number | null;
    size?: 'xs' | 'row' | 'sm' | 'md' | 'lg';
    className?: string;
}

const SIZES: Record<NonNullable<SrmSwatchProps['size']>, string> = {
    xs: 'h-10 w-10',
    row: 'h-12 w-12',
    sm: 'h-16 w-16',
    md: 'h-28 w-28',
    lg: 'h-full w-full',
};

const ICON_SIZES: Record<NonNullable<SrmSwatchProps['size']>, string> = {
    xs: 'size-5',
    row: 'size-5',
    sm: 'size-6',
    md: 'size-10',
    lg: 'size-16',
};

const SrmSwatch = ({ srm, size = 'md', className = '' }: SrmSwatchProps) => {
    const label = srm === null ? 'Colour not recorded' : `${srmName(srm)}, ${srm} SRM`;

    return (
        <div
            role="img"
            aria-label={label}
            title={label}
            className={`${SIZES[size]} ${className} flex shrink-0 items-center justify-center rounded-lg ring-1 ring-base-content/30 ring-inset ${srm === null ? 'bg-base-200' : ''}`}
            style={srm === null ? undefined : { backgroundColor: srmHex(srm) }}
        >
            {srm === null && (
                <GlassHalf
                    className={`${ICON_SIZES[size]} text-base-content/30`}
                    aria-hidden="true"
                />
            )}
        </div>
    );
};

export default SrmSwatch;
