import { useId } from 'react';

interface StarRatingProps {
    value: number;
    max?: number;
    size?: 'xs' | 'sm' | 'md' | 'lg' | 'xl';
    onChange?: (value: number) => void;
    label?: string;
}

const SIZE_CLASS: Record<NonNullable<StarRatingProps['size']>, string> = {
    xs: 'rating-xs',
    sm: 'rating-sm',
    md: 'rating-md',
    lg: 'rating-lg',
    xl: 'rating-xl',
};

/** Read-only when `onChange` is omitted, interactive otherwise. */
const StarRating = ({ value, max = 5, size = 'sm', onChange, label }: StarRatingProps) => {
    const name = useId();
    const stars = Array.from({ length: max }, (_, i) => i + 1);

    if (!onChange) {
        const rounded = Math.round(value * 10) / 10;
        return (
            <div
                role="img"
                className={`rating ${SIZE_CLASS[size]}`}
                aria-label={label ?? `${rounded} out of ${max} stars`}
            >
                {stars.map((n) => {
                    const fill = Math.round(Math.min(Math.max(rounded - (n - 1), 0), 1) * 100);
                    return (
                        <div
                            key={n}
                            aria-hidden="true"
                            data-fill={fill}
                            className="mask mask-star"
                            // daisyUI dims every read-only star to 20% and lights whole stars
                            // only, so a gradient draws the partial fill at full opacity instead.
                            style={{
                                opacity: 1,
                                background: `linear-gradient(to right, var(--color-warning) ${fill}%, color-mix(in oklab, var(--color-base-content) 20%, transparent) ${fill}%)`,
                            }}
                        />
                    );
                })}
            </div>
        );
    }

    return (
        <div className={`rating gap-1 ${SIZE_CLASS[size]}`}>
            {stars.map((n) => (
                <input
                    key={n}
                    type="radio"
                    name={name}
                    className="mask mask-star bg-warning"
                    checked={value === n}
                    onChange={() => onChange(n)}
                    aria-label={`Rate ${n} of ${max}`}
                />
            ))}
        </div>
    );
};

export default StarRating;
