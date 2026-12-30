import { lazy, Suspense, useMemo } from 'react';
import ClientOnly from '../../../../../components/ClientOnly';
import EmptyState from '../../../../../components/ui/EmptyState';
import type { RegionStyleStats } from '../../../utils/filler-style-stats';
import type { RegionSelection } from '../../../hooks/useRegionSelection';
import { toRegionPoints } from '../../../utils/region-points';
import SectionHeading from '../SectionHeading';
import RegionLeaderboard from './RegionLeaderboard';

const RegionStyleMap = lazy(() => import('./RegionStyleMap'));

const MAP_PLACEHOLDER_CLASS =
    'skeleton aspect-[2/1] min-h-64 max-h-[27.5rem] w-full rounded-[0.625rem]';

interface RegionStyleSectionProps {
    regions: RegionStyleStats[];
    selection: RegionSelection;
}

const RegionStyleSection = ({ regions, selection }: RegionStyleSectionProps) => {
    // Memoized so the map's flyTo effect, which depends on this array's identity,
    // doesn't re-fire on every render of this section.
    const points = useMemo(() => toRegionPoints(regions), [regions]);
    const sorted = [...regions].sort((a, b) =>
        `${a.countryName}${a.regionName}`.localeCompare(`${b.countryName}${b.regionName}`),
    );

    return (
        <section id="styles-by-region" className="flex flex-col gap-4">
            <SectionHeading title="What each region drinks">
                See each region’s favourite. Markers take the colour of its most listed style.
            </SectionHeading>

            {/* Stays mounted so screen readers announce the change of text. */}
            <p role="status" className="sr-only">
                {selection.pending ? 'Finding your region' : ''}
            </p>

            <div className="flex flex-wrap items-start gap-4">
                <div className="@container min-w-0 flex-[1_1_300px]">
                    <div className="grid grid-cols-1 gap-3 @xl:grid-cols-[minmax(0,1fr)_auto]">
                        <div className="flex flex-col gap-1">
                            <label htmlFor="region-picker" className="text-sm font-semibold">
                                Region
                            </label>
                            <select
                                id="region-picker"
                                className="select w-full"
                                value={selection.region?.code ?? ''}
                                onChange={(event) => selection.select(event.target.value)}
                            >
                                <option value="" disabled>
                                    Pick a region
                                </option>
                                {sorted.map((region) => (
                                    <option key={region.code} value={region.code}>
                                        {region.regionName}, {region.countryName}
                                    </option>
                                ))}
                            </select>
                        </div>
                        <button
                            type="button"
                            className="btn btn-outline btn-primary @xl:self-end"
                            onClick={selection.requestLocation}
                        >
                            Use my location
                        </button>

                        <div className="col-span-full">
                            {selection.pending ? (
                                <div aria-hidden="true" className="card bg-base-100 shadow">
                                    <div className="card-body gap-3 p-4">
                                        <div className="skeleton h-6 w-3/4" />
                                        <div className="skeleton h-4 w-1/2" />
                                        {[0, 1, 2, 3].map((row) => (
                                            <div key={row} className="skeleton h-14 w-full" />
                                        ))}
                                    </div>
                                </div>
                            ) : selection.region ? (
                                <RegionLeaderboard
                                    region={selection.region}
                                    fromLocation={selection.fromLocation}
                                />
                            ) : (
                                <EmptyState>
                                    {`Choose one of ${regions.length} regions from the list or the map to see its favourites.`}
                                </EmptyState>
                            )}
                        </div>
                    </div>
                </div>

                <div className="min-w-0 flex-[999_1_min(100%,480px)]">
                    <ClientOnly fallback={<div className={MAP_PLACEHOLDER_CLASS} />}>
                        {() => (
                            <Suspense fallback={<div className={MAP_PLACEHOLDER_CLASS} />}>
                                <RegionStyleMap
                                    points={points}
                                    selectedCode={selection.region?.code ?? null}
                                    onSelect={selection.select}
                                />
                            </Suspense>
                        )}
                    </ClientOnly>
                </div>
            </div>
        </section>
    );
};

export default RegionStyleSection;
