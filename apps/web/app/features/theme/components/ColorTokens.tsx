import { biergartenThemes } from '../themes';
import GuideCard from './GuideCard';

// Full class names, so that Tailwind finds each one in the source.
const TOKENS = [
    { name: 'base-100', className: 'bg-base-100 text-base-content' },
    { name: 'base-200', className: 'bg-base-200 text-base-content' },
    { name: 'base-300', className: 'bg-base-300 text-base-content' },
    { name: 'primary', className: 'bg-primary text-primary-content' },
    { name: 'secondary', className: 'bg-secondary text-secondary-content' },
    { name: 'accent', className: 'bg-accent text-accent-content' },
    { name: 'neutral', className: 'bg-neutral text-neutral-content' },
    { name: 'info', className: 'bg-info text-info-content' },
    { name: 'success', className: 'bg-success text-success-content' },
    { name: 'warning', className: 'bg-warning text-warning-content' },
    { name: 'error', className: 'bg-error text-error-content' },
];

const ColorTokens = () => (
    <GuideCard title="Colour tokens">
        <p className="m-0 text-sm text-base-content/70">
            Each swatch shows its text colour on its fill.
        </p>
        {/* The negative margin removes the outer part of the border spacing. */}
        <table
            aria-label="Colour tokens by theme"
            className="-m-2 w-[calc(100%+1rem)] table-fixed border-separate border-spacing-2"
        >
            <colgroup>
                <col className="w-[26%]" />
            </colgroup>
            <thead>
                <tr>
                    <td />
                    {biergartenThemes.map((theme) => (
                        <th key={theme.value} scope="col" className="text-xs font-semibold">
                            {theme.shortLabel}
                        </th>
                    ))}
                </tr>
            </thead>
            <tbody>
                {TOKENS.map((token) => (
                    <tr key={token.name}>
                        <th
                            scope="row"
                            className="text-left text-xs font-normal text-base-content/70"
                        >
                            {token.name}
                        </th>
                        {biergartenThemes.map((theme) => (
                            <td key={theme.value}>
                                <span
                                    data-theme={theme.value}
                                    title={`${theme.shortLabel} ${token.name}`}
                                    className={`block rounded-selector text-center text-xs leading-8 font-semibold ring-1 ring-base-content/20 ring-inset ${token.className}`}
                                >
                                    Aa
                                </span>
                            </td>
                        ))}
                    </tr>
                ))}
            </tbody>
        </table>
    </GuideCard>
);

export default ColorTokens;
