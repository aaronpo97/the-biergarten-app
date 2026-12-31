import { Link } from 'react-router';
import type { Brewery } from '../../../../breweries/breweries.server';
import { FILLER_BEER_COUNTS } from '../../../utils/filler-beer-counts';
import { formatCityState } from '../../../../breweries/utils/format-address';

interface PartnerBreweriesProps {
    breweries: Brewery[];
}

const PartnerBreweries = ({ breweries }: PartnerBreweriesProps) => (
    <section className="mx-auto flex max-w-7xl flex-col gap-8 px-5 py-12 sm:py-16 tablet:max-lg:px-8">
        <div className="flex flex-wrap items-center justify-between gap-4">
            <div className="flex flex-col gap-1">
                <h2 className="m-0 font-serif text-section">Discover our partner breweries</h2>
                <p className="m-0 text-[var(--color-muted)]">
                    A few recent additions to the directory.
                </p>
            </div>

            <Link
                to="/breweries"
                className="inline-flex min-h-11 items-center text-sm font-medium text-primary underline hover:text-secondary"
            >
                View all breweries
            </Link>
        </div>

        {breweries.length === 0 ? (
            <p className="m-0 text-[var(--color-muted)]">No breweries have been posted yet.</p>
        ) : (
            <div className="grid gap-4 grid-cols-[repeat(auto-fit,minmax(min(100%,16rem),1fr))]">
                {breweries.map((brewery, index) => (
                    <div key={brewery.breweryPostId} className="card bg-base-100 shadow-sm">
                        <div className="card-body gap-3 p-4">
                            <div className="flex items-start justify-between gap-3">
                                <h3 className="card-title m-0 font-serif text-lg">
                                    {brewery.breweryName}
                                </h3>
                                <span className="badge border-base-300 bg-base-300 whitespace-nowrap">
                                    {FILLER_BEER_COUNTS[index % FILLER_BEER_COUNTS.length]} beers
                                </span>
                            </div>

                            {brewery.location && (
                                <p className="m-0 text-sm text-[var(--color-muted)]">
                                    {formatCityState(brewery.location)}
                                </p>
                            )}

                            <p className="m-0 line-clamp-3 leading-normal">{brewery.description}</p>

                            <div className="card-actions">
                                <Link
                                    to={`/breweries/${brewery.breweryPostId}`}
                                    className="btn btn-sm"
                                >
                                    View brewery
                                </Link>
                            </div>
                        </div>
                    </div>
                ))}
            </div>
        )}
    </section>
);

export default PartnerBreweries;
