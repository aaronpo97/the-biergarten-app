/**
 * Base-300 fill button, 36px high. Touch screens keep the 40px height from app.css.
 * daisyUI draws the focus outline in the button colour, which is too faint on base-200.
 */
export const QUIET_BUTTON =
    'btn btn-sm [--btn-color:var(--color-base-300)] focus-visible:outline-base-content pointer-fine:[--size:2.25rem]';

/** Non-interactive base-300 label. */
export const DETAIL_BADGE = 'badge h-auto border-base-300 bg-base-300 px-2.25 py-0.5 text-xs';
