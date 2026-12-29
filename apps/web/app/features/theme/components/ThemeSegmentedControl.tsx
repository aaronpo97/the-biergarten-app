import { useState } from 'react';
import { useRouteLoaderData } from 'react-router';
import type { loader as rootLoader } from '../../../root';
import { applyTheme } from '../applyTheme';
import { biergartenThemes, defaultThemeName, type ThemeName } from '../themes';

interface ThemeSegmentedControlProps {
    /** `short` renders "Lager"; `full` renders "Biergarten Lager". */
    labels?: 'full' | 'short';
    className?: string;
    onChange?: (theme: ThemeName) => void;
}

const ThemeSegmentedControl = ({
    labels = 'full',
    className = 'grid grid-cols-2 gap-2',
    onChange,
}: ThemeSegmentedControlProps) => {
    const rootTheme = useRouteLoaderData<typeof rootLoader>('root')?.theme ?? defaultThemeName;
    const [selectedTheme, setSelectedTheme] = useState<ThemeName>(rootTheme);

    return (
        <div className={className} role="radiogroup" aria-label="Theme selector">
            {biergartenThemes.map((theme) => {
                const checked = selectedTheme === theme.value;

                return (
                    <label
                        key={theme.value}
                        className={`group flex min-h-20 cursor-pointer items-center gap-3 rounded-box border p-3 text-left transition-all duration-200 has-[:focus-visible]:outline-2 has-[:focus-visible]:outline-offset-2 has-[:focus-visible]:outline-base-content ${
                            checked
                                ? 'border-primary bg-primary text-primary-content shadow-md'
                                : 'border-base-content/15 bg-base-200/45 hover:-translate-y-0.5 hover:border-primary/50 hover:bg-base-200'
                        }`}
                    >
                        <input
                            type="radio"
                            name="theme"
                            value={theme.value}
                            className="sr-only"
                            checked={checked}
                            onChange={() => {
                                setSelectedTheme(theme.value);
                                applyTheme(theme.value);
                                onChange?.(theme.value);
                            }}
                        />
                        <span
                            aria-hidden="true"
                            className={`size-9 shrink-0 rounded-full border-4 shadow-inner transition-transform duration-200 group-hover:scale-105 ${
                                checked ? 'border-primary-content/70' : 'border-base-100'
                            }`}
                            style={{ background: theme.swatch }}
                        />
                        <span className="min-w-0">
                            <span className="block truncate text-sm font-bold">
                                {labels === 'short' ? theme.shortLabel : theme.label}
                            </span>
                            <span
                                className={`mt-0.5 block truncate text-xs ${
                                    checked ? 'text-primary-content/75' : 'text-base-content/60'
                                }`}
                            >
                                {theme.shortVibe}
                            </span>
                        </span>
                    </label>
                );
            })}
        </div>
    );
};

export default ThemeSegmentedControl;
