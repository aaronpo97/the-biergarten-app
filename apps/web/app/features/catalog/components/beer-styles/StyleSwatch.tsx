import { srmGradient, srmName } from '../../utils/srm-colour';

interface StyleSwatchProps {
    minSrm: number;
    maxSrm: number;
    size?: 'dot' | 'sm' | 'md' | 'lg';
}

const SIZES = {
    dot: 'h-4.5 w-4.5 rounded-full',
    sm: 'h-5 w-5 rounded-selector',
    md: 'h-8 w-8 rounded-selector',
    lg: 'h-12 w-12 rounded-selector',
};

const StyleSwatch = ({ minSrm, maxSrm, size = 'md' }: StyleSwatchProps) => (
    <span
        role="img"
        aria-label={`${srmName(maxSrm)}, ${minSrm} to ${maxSrm} SRM`}
        title={`${srmName(maxSrm)}, ${minSrm}–${maxSrm} SRM`}
        className={`${SIZES[size]} shrink-0 ring-1 ring-base-content/35 ring-inset`}
        style={{ background: srmGradient(minSrm, maxSrm) }}
    />
);

export default StyleSwatch;
