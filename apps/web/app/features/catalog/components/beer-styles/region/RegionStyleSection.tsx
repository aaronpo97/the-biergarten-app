import { MapPin } from 'iconoir-react';
import { lazy, Suspense, useMemo } from 'react';
import ClientOnly from '../../../../../components/ClientOnly';
import type { RegionStyleStats } from '../../../utils/filler-style-stats';
import { COLOUR_BANDS, srmHex } from '../../../utils/srm-colour';
import type { RegionSelection } from '../../../hooks/useRegionSelection';
import { toRegionPoints } from '../../../utils/region-points';
import RegionLeaderboard from './RegionLeaderboard';

const RegionStyleMap = lazy(() => import('./RegionStyleMap'));

const MAP_PLACEHOLDER_CLASS = 'skeleton h-[26rem] w-full rounded-box lg:h-full lg:min-h-[32rem]';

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
        <section id="styles-by-region" className="mx-auto max-w-7xl px-5 pt-11">
            <div className="mb-3.5 flex flex-wrap items-baseline justify-between gap-x-4 gap-y-2">
                <h2 className="m-0 font-serif text-section">What each region drinks</h2>
                <p className="m-0 text-sm text-base-content/70">
                    Every marker is tinted by the style that region lists most
                </p>
            </div>

            <div className="grid items-stretch gap-5 lg:grid-cols-[24rem_1fr]">
                <div className="order-2 flex flex-col gap-3 lg:order-1">
                    <div className="flex flex-col gap-2 sm:flex-row sm:items-end lg:flex-col lg:items-stretch">
                        <div className="grow space-y-1">
                            <label
                                htmlFor="region-picker"
                                className="label text-sm font-semibold text-base-content"
                            >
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
                            className="btn btn-outline btn-primary"
                            onClick={selection.requestLocation}
                        >
                            <MapPin className="h-4 w-4" aria-hidden="true" />
                            Use my location
                        </button>
                    </div>

                    {selection.pending ? (
                        <div className="card bg-base-100 shadow">
                            <div className="card-body gap-2 p-4 sm:p-6">
                                <h3 className="card-title text-lg leading-tight">
                                    Finding your region
                                </h3>
                                <p className="m-0 text-sm text-base-content/70">
                                    Waiting on your browser for a location fix.
                                </p>
                            </div>
                        </div>
                    ) : selection.region ? (
                        <RegionLeaderboard
                            region={selection.region}
                            fromLocation={selection.fromLocation}
                        />
                    ) : (
                        <div className="card bg-base-100 shadow">
                            <div className="card-body gap-2 p-4 sm:p-6">
                                <h3 className="card-title text-lg leading-tight">
                                    No region selected
                                </h3>
                                <p className="m-0 text-sm text-base-content/70">
                                    {`Pick one of the ${regions.length} regions above, or choose a marker on the map, to see what it drinks.`}
                                </p>
                            </div>
                        </div>
                    )}

                    <ul className="m-0 flex list-none flex-wrap gap-x-4 gap-y-1.5 p-0">
                        {COLOUR_BANDS.map((band) => (
                            <li
                                key={band.id}
                                className="flex items-center gap-1.5 text-xs text-base-content/70"
                            >
                                <span
                                    aria-hidden="true"
                                    className="h-3 w-3 shrink-0 rounded-selector ring-1 ring-base-content/25 ring-inset"
                                    style={{ background: srmHex(band.max - 2) }}
                                />
                                {band.label}
                            </li>
                        ))}
                    </ul>
                </div>

                <div className="order-1 lg:order-2">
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
