import { useSyncExternalStore } from 'react';

const DATE_FORMAT: Intl.DateTimeFormatOptions = {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
};

const HAS_OFFSET = /(Z|[+-]\d{2}:?\d{2})$/i;
const DATE_ONLY = /^\d{4}-\d{2}-\d{2}$/;

/**
 * Parses an API timestamp as UTC.
 * The API stores UTC in DATETIME2 and serialises it with no offset, and `Date.parse` reads an
 * offset-less date-time as local time, so the `Z` is added here. `Date.parse` already reads a
 * date-only value as UTC, so that form is passed through unchanged.
 * @throws {Error} When the value is not a timestamp that `Date` can parse.
 */
export const parseApiDate = (iso: string): Date => {
    const date = new Date(HAS_OFFSET.test(iso) || DATE_ONLY.test(iso) ? iso : `${iso}Z`);
    if (Number.isNaN(date.getTime())) {
        throw new Error(`parseApiDate: "${iso}" is not a valid API timestamp.`);
    }
    return date;
};

/** Formats an API timestamp as "15 December 2026" in the given time zone (the runtime's by default). */
export const formatApiDate = (iso: string, timeZone?: string): string =>
    parseApiDate(iso).toLocaleDateString('en-GB', { ...DATE_FORMAT, timeZone });

const noop = () => undefined;
const emptySubscribe = () => noop;

interface LocalDateProps {
    /** An API timestamp in UTC, with or without an offset. */
    value: string;
}

/**
 * Shows a date in the viewer's time zone.
 * The server does not know that zone, so the server render and the hydration render both use UTC
 * (they must match), and the component switches to the viewer's zone after it mounts.
 */
const LocalDate = ({ value }: LocalDateProps) => {
    const mounted = useSyncExternalStore(
        emptySubscribe,
        () => true,
        () => false,
    );
    const date = parseApiDate(value);

    return (
        <time dateTime={date.toISOString()}>
            {formatApiDate(value, mounted ? undefined : 'UTC')}
        </time>
    );
};

export default LocalDate;
