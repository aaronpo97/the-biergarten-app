import { data, Link, redirect, useNavigation } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { requireAuth, setCookieHeaders } from '../../auth/auth.server';
import { useActionErrorToast } from '../../auth/hooks/useActionErrorToast';
import { getBreweryById } from '../../breweries/breweries.server';
import { createBeer, getBeerStyles } from '../beers.server';
import BeerForm from '../components/beers/form/BeerForm';
import BeerFormPage from '../components/beers/form/BeerFormPage';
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

    if (!brewery) {
        return (
            <BeerFormPage title="Add a beer">
                <div className="card bg-base-100 shadow-sm">
                    <div className="card-body gap-2 p-4">
                        <p className="m-0 text-base text-base-content/70">
                            Each beer belongs to a brewery. Open the brewery&apos;s page and select
                            &ldquo;Add a beer&rdquo;.
                        </p>
                        <Link
                            to="/breweries/directory"
                            className="btn mt-2 h-9 w-full btn-primary pointer-coarse:h-10"
                        >
                            Find the brewery
                        </Link>
                    </div>
                </div>
            </BeerFormPage>
        );
    }

    return (
        <BeerFormPage
            title="Add a beer"
            subtitle={brewery.breweryName}
            back={{
                to: `/breweries/${brewery.breweryPostId}`,
                label: `Back to ${brewery.breweryName}`,
            }}
        >
            <div className="card bg-base-100 shadow-sm">
                <div className="card-body p-4">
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
                        error={actionData?.error}
                        isSubmitting={navigation.state === 'submitting'}
                        submitLabel="Add beer"
                        submittingLabel="Adding beer…"
                    />
                </div>
            </div>
        </BeerFormPage>
    );
};

export default NewBeer;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
