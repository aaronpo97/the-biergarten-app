import { useId, useState } from 'react';
import { useRouteLoaderData } from 'react-router';
import type { loader as rootLoader } from '../../../root';
import { applyTheme } from '../applyTheme';
import { biergartenThemes, defaultThemeName, type ThemeName } from '../themes';

/** The theme picker of the guide. Each tile is drawn in the theme that it selects. */
const ThemeTiles = () => {
    const rootTheme = useRouteLoaderData<typeof rootLoader>('root')?.theme ?? defaultThemeName;
    const [selectedTheme, setSelectedTheme] = useState<ThemeName>(rootTheme);
    const id = useId();

    return (
        <div
            role="radiogroup"
            aria-label="Theme selector"
            className="grid grid-cols-[repeat(auto-fit,minmax(min(100%,9.5rem),1fr))] gap-3"
        >
            {biergartenThemes.map((theme) => {
                const checked = selectedTheme === theme.value;

                return (
                    <label
                        key={theme.value}
                        data-theme={theme.value}
                        className={`flex min-w-0 cursor-pointer flex-col justify-between gap-4 rounded-box border border-base-300 bg-base-100 p-4 text-base-content transition-colors duration-150 hover:border-primary has-[:focus-visible]:outline-base-content has-[:focus-visible]:outline-offset-4 has-[:focus-visible]:outline-dashed ${
                            checked ? 'outline-3 outline-offset-2 outline-primary' : ''
                        }`}
                    >
                        <input
                            type="radio"
                            name="theme"
                            value={theme.value}
                            className="sr-only"
                            aria-label={theme.label}
                            aria-describedby={`${id}-${theme.value}`}
                            checked={checked}
                            onChange={() => {
                                setSelectedTheme(theme.value);
                                applyTheme(theme.value);
                            }}
                        />
                        <span className="flex flex-col gap-1">
                            <span className="flex items-baseline justify-between gap-2">
                                <span className="font-serif text-2xl leading-tight font-extrabold">
                                    {theme.shortLabel}
                                </span>
                                {checked && (
                                    <span className="text-xs font-semibold text-[var(--color-muted)]">
                                        Active
                                    </span>
                                )}
                            </span>
                            <span
                                id={`${id}-${theme.value}`}
                                className="text-xs text-[var(--color-muted)]"
                            >
                                {theme.vibe}
                            </span>
                        </span>
                        <span aria-hidden="true" className="flex flex-col gap-3">
                            <span className="flex flex-wrap items-center gap-2">
                                <span className="rounded-field bg-primary px-3 py-1.5 text-xs font-semibold text-primary-content">
                                    Check in
                                </span>
                                <span className="badge border-base-300 bg-base-300 text-xs">
                                    Pale Ale
                                </span>
                            </span>
                            <span className="flex h-3 overflow-hidden rounded-selector">
                                <span className="flex-1 bg-primary" />
                                <span className="flex-1 bg-secondary" />
                                <span className="flex-1 bg-accent" />
                                <span className="flex-1 bg-neutral" />
                            </span>
                        </span>
                    </label>
                );
            })}
        </div>
    );
};

export default ThemeTiles;
