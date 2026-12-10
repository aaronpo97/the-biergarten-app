import { data, Link, redirect, useNavigation } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { requireAuth, setCookieHeaders } from '../../auth/auth.server';
import { useActionErrorToast } from '../../auth/hooks/useActionErrorToast';
import { getBreweryById } from '../../breweries/breweries.server';
import { createBeer, getBeerStyles } from '../beers.server';
import BeerForm from '../components/beers/form/BeerForm';
import { parseBeerForm, toBeerFormFailure } from '../utils/beer-form-action';
import type { Route } from './+types/beer-new';

export const meta = ({}: Route.MetaArgs) => [
    { title: 'Add a beer | The Biergarten App' },
    { name: 'description', content: 'Add a beer to a brewery on The Biergarten App.' },
];

const breweryIdFrom = (request: Request) => new URL(request.url).searchParams.get('breweryId');

export const loader = async ({ request }: Route.LoaderArgs) => {
    const { auth, setCookie } = await requireAuth(request);
    const breweryId = breweryIdFrom(request);

    // A beer belongs to one brewery, so the form starts from a brewery page. Without one,
    // the page asks the person to choose a brewery first.
    if (!breweryId) {
        return data({ brewery: null, styles: [] }, setCookieHeaders(setCookie));
    }

    const [brewery, styles] = await Promise.all([
        getBreweryById(breweryId, auth.accessToken),
        getBeerStyles(),
    ]);
    if (!brewery) {
        throw data('Brewery not found.', { status: 404, statusText: 'Not Found' });
    }

    return data(
        {
            brewery: { breweryPostId: brewery.breweryPostId, breweryName: brewery.breweryName },
            styles,
        },
        setCookieHeaders(setCookie),
    );
};

export const action = async ({ request }: Route.ActionArgs) => {
    const { auth, setCookie } = await requireAuth(request);
    const breweryId = breweryIdFrom(request);
    if (!breweryId) {
        throw data('A brewery is required to add a beer.', {
            status: 400,
            statusText: 'Bad Request',
        });
    }

    const parsed = parseBeerForm(await request.formData());
    if ('failure' in parsed) return data(parsed.failure, setCookieHeaders(setCookie));

    try {
        const beer = await createBeer(breweryId, parsed.values, auth.accessToken);
        return redirect(`/beers/${beer.beerPostId}`, setCookieHeaders(setCookie));
    } catch (err) {
        return data(toBeerFormFailure(err), setCookieHeaders(setCookie));
    }
};

const NewBeer = ({ loaderData, actionData }: Route.ComponentProps) => {
    const { brewery, styles } = loaderData;
    const navigation = useNavigation();

    useActionErrorToast(actionData?.error);

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="mx-auto max-w-2xl px-5 pt-6 sm:pt-10 pb-16">
                {brewery ? (
                    <>
                        <Link
                            to={`/breweries/${brewery.breweryPostId}`}
                            className="link link-hover text-sm text-base-content/70"
                        >
                            &larr; Back to {brewery.breweryName}
                        </Link>
                        <h1 className="font-serif text-4xl font-bold leading-tight mt-2 mb-6">
                            Add a beer to {brewery.breweryName}
                        </h1>
                        <div className="card bg-base-100 shadow">
                            <div className="card-body">
                                <BeerForm
                                    styles={styles}
                                    defaults={{
                                        name: '',
                                        description: '',
                                        abv: '',
                                        ibu: '',
                                        beerStyleId: '',
                                    }}
                                    fieldErrors={actionData?.fieldErrors}
                                    isSubmitting={navigation.state === 'submitting'}
                                    submitLabel="Add beer"
                                    submittingLabel="Adding beer…"
                                />
                            </div>
                        </div>
                    </>
                ) : (
                    <div className="card bg-base-100 shadow">
                        <div className="card-body gap-3">
                            <h1 className="font-serif text-3xl font-bold m-0">Add a beer</h1>
                            <p className="m-0 text-base-content/70">
                                Each beer belongs to a brewery. Open the brewery&apos;s page and
                                select &ldquo;Add a beer&rdquo;.
                            </p>
                            <Link to="/breweries/directory" className="btn btn-primary self-start">
                                Find the brewery
                            </Link>
                        </div>
                    </div>
                )}
            </div>
        </div>
    );
};

export default NewBeer;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
