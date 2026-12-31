import { useId, useState } from 'react';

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
    const [preview, setPreview] = useState(0);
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
        <div
            role="radiogroup"
            aria-label={label ?? 'Rating'}
            // The star mask clips an outline on the input, so the group draws it.
            className={`rating gap-1 rounded-field has-[:focus-visible]:outline-2 has-[:focus-visible]:outline-primary ${SIZE_CLASS[size]}`}
            onMouseLeave={() => setPreview(0)}
        >
            {stars.map((n) => (
                <input
                    key={n}
                    type="radio"
                    name={name}
                    className="mask mask-star"
                    // daisyUI dims unlit stars to 20%, which hides an unrated control,
                    // so unlit stars take a solid grey instead.
                    style={{
                        opacity: 1,
                        background:
                            n <= (preview || value)
                                ? 'var(--color-warning)'
                                : 'color-mix(in oklab, var(--color-base-content) 50%, transparent)',
                    }}
                    onMouseEnter={() => setPreview(n)}
                    checked={value === n}
                    onChange={() => {
                        setPreview(0);
                        onChange(n);
                    }}
                    aria-label={`Rate ${n} of ${max}`}
                />
            ))}
        </div>
    );
};

export default StarRating;
