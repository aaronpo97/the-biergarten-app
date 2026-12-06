import { GlassHalf } from 'iconoir-react';
import { srmHex, srmName } from '../../utils/srm-colour';

interface SrmSwatchProps {
    /** Null when the beer has no recorded colour; the swatch then shows a neutral tile. */
    srm: number | null;
    size?: 'sm' | 'md' | 'lg';
    className?: string;
}

const SIZES: Record<NonNullable<SrmSwatchProps['size']>, string> = {
    sm: 'h-16 w-16',
    md: 'h-28 w-28',
    lg: 'h-full w-full',
};

const ICON_SIZES: Record<NonNullable<SrmSwatchProps['size']>, string> = {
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
            className={`${SIZES[size]} ${className} flex shrink-0 items-center justify-center rounded-box ring-1 ring-base-content/15 ring-inset ${srm === null ? 'bg-base-200' : ''}`}
            style={srm === null ? undefined : { backgroundColor: srmHex(srm) }}
        >
            <GlassHalf
                className={`${ICON_SIZES[size]} ${srm === null ? 'text-base-content/30' : 'text-black/25'}`}
                aria-hidden="true"
            />
        </div>
    );
};

export default SrmSwatch;
