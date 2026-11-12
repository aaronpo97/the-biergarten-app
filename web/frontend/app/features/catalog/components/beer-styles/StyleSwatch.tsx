import { srmGradient, srmName } from '../../utils/srm-colour';

interface StyleSwatchProps {
    minSrm: number;
    maxSrm: number;
    size?: 'sm' | 'md' | 'lg';
}

const SIZES = {
    sm: 'h-5 w-5',
    md: 'h-8 w-8',
    lg: 'h-12 w-12',
};

const StyleSwatch = ({ minSrm, maxSrm, size = 'md' }: StyleSwatchProps) => (
    <span
        role="img"
        aria-label={`${srmName(maxSrm)}, ${minSrm} to ${maxSrm} SRM`}
        title={`${srmName(maxSrm)}, ${minSrm}–${maxSrm} SRM`}
        className={`${SIZES[size]} shrink-0 rounded-selector ring-1 ring-base-content/25 ring-inset`}
        style={{ background: srmGradient(minSrm, maxSrm) }}
    />
);

export default StyleSwatch;
