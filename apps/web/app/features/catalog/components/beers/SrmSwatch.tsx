import { GlassHalf } from 'iconoir-react';
import { srmHex, srmName } from '../../utils/srm-colour';

interface SrmSwatchProps {
    srm: number;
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

const SrmSwatch = ({ srm, size = 'md', className = '' }: SrmSwatchProps) => (
    <div
        role="img"
        aria-label={`${srmName(srm)}, ${srm} SRM`}
        title={`${srmName(srm)}, ${srm} SRM`}
        className={`${SIZES[size]} ${className} flex shrink-0 items-center justify-center rounded-box ring-1 ring-base-content/15 ring-inset`}
        style={{ backgroundColor: srmHex(srm) }}
    >
        <GlassHalf className={`${ICON_SIZES[size]} text-black/25`} aria-hidden="true" />
    </div>
);

export default SrmSwatch;
