import { Link } from 'react-router';
import type { Brewery } from '../../breweries.server';
import { formatCityState } from '../../utils/format-address';

interface RecentBreweriesProps {
    breweries: Brewery[];
    /** Size of the whole directory, shown on the link to it. */
    totalCount: number;
}

const RecentBreweries = ({ breweries, totalCount }: RecentBreweriesProps) => {
    if (totalCount === 0) return null;

    return (
        <section className="card h-full bg-base-100 shadow">
            <div className="card-body gap-2 p-4 tablet:px-6">
                {breweries.length > 0 && (
                    <>
                        <h2 className="card-title m-0 text-subsection">Recently added</h2>
                        <ul className="m-0 flex list-none flex-col divide-y divide-base-300 p-0">
                            {breweries.map((brewery) => (
                                <li key={brewery.breweryPostId}>
                                    <Link
                                        to={`/breweries/${brewery.breweryPostId}`}
                                        className="group block py-3"
                                    >
                                        <h3 className="mb-1 line-clamp-2 font-serif text-lg leading-tight group-hover:text-primary">
                                            {brewery.breweryName}
                                        </h3>
                                        <p className="m-0 truncate text-sm text-base-content/70">
                                            {brewery.location
                                                ? formatCityState(brewery.location)
                                                : 'Address unavailable'}
                                        </p>
                                    </Link>
                                </li>
                            ))}
                        </ul>
                    </>
                )}
                <Link
                    to="/breweries/directory"
                    className="link link-primary inline-flex min-h-11 items-center self-start text-sm font-semibold"
                >
                    View all {totalCount} breweries
                </Link>
            </div>
        </section>
    );
};

export default RecentBreweries;
