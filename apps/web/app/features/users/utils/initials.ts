/** First letters of the first two words, or the first two letters of a single word. */
export const initials = (name: string) => {
    const [first = '', second] = name.trim().split(/\s+/);
    // Array.from splits by code point, so an emoji stays whole.
    const letters = second
        ? [Array.from(first)[0], Array.from(second)[0]]
        : Array.from(first).slice(0, 2);
    return letters.join('').toUpperCase();
};
