import { data, Link, redirect, useNavigation } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { requireAuth, setCookieHeaders } from '../../auth/auth.server';
import { useActionErrorToast } from '../../auth/hooks/useActionErrorToast';
import { getBeerById, getBeerStyles, updateBeer } from '../beers.server';
import BeerForm from '../components/beers/form/BeerForm';
import { parseBeerForm, toBeerFormFailure } from '../utils/beer-form-action';
import type { Route } from './+types/beer-edit';

export const meta = ({ loaderData }: Route.MetaArgs) => [
    { title: `Edit ${loaderData?.beer.name ?? 'beer'} | The Biergarten App` },
    { name: 'description', content: 'Edit a beer on The Biergarten App.' },
];

export const loader = async ({ request, params }: Route.LoaderArgs) => {
    const { auth, setCookie } = await requireAuth(request);
    const [beer, styles] = await Promise.all([getBeerById(params.id), getBeerStyles()]);

    if (!beer) {
        throw data('Beer not found.', { status: 404, statusText: 'Not Found' });
    }
    if (beer.postedById !== auth.userAccountId) {
        throw data('Only the person who added this beer can edit it.', {
            status: 403,
            statusText: 'Forbidden',
        });
    }

    return data({ beer, styles }, setCookieHeaders(setCookie));
};

export const action = async ({ request, params }: Route.ActionArgs) => {
    const { auth, setCookie } = await requireAuth(request);
    const form = await request.formData();
    const rowVersion = form.get('rowVersion');
    if (typeof rowVersion !== 'string' || rowVersion === '') {
        throw data('The edit form is missing its version. Reload the page and try again.', {
            status: 400,
            statusText: 'Bad Request',
        });
    }

    const parsed = parseBeerForm(form);
    if ('failure' in parsed) return data(parsed.failure, setCookieHeaders(setCookie));

    try {
        await updateBeer(params.id, rowVersion, parsed.values, auth.accessToken);
        return redirect(`/beers/${params.id}`, setCookieHeaders(setCookie));
    } catch (err) {
        return data(toBeerFormFailure(err), setCookieHeaders(setCookie));
    }
};

const EditBeer = ({ loaderData, actionData }: Route.ComponentProps) => {
    const { beer, styles } = loaderData;
    const navigation = useNavigation();

    useActionErrorToast(actionData?.error);

    return (
        <div className="min-h-dvh bg-base-200">
            <div className="mx-auto max-w-2xl px-5 pt-6 sm:pt-10 pb-16">
                <Link
                    to={`/beers/${beer.beerPostId}`}
                    className="link link-hover text-sm text-base-content/70"
                >
                    &larr; Back to {beer.name}
                </Link>
                <h1 className="font-serif text-4xl font-bold leading-tight mt-2 mb-1">
                    Edit {beer.name}
                </h1>
                <p className="text-base-content/70 mb-6">Brewed by {beer.brewery.breweryName}</p>
                {actionData?.error && (
                    <div role="alert" className="alert alert-error mb-4">
                        {actionData.error}
                    </div>
                )}
                <div className="card bg-base-100 shadow">
                    <div className="card-body">
                        <BeerForm
                            styles={styles}
                            defaults={{
                                name: beer.name,
                                description: beer.description,
                                abv: String(beer.abv),
                                ibu: String(beer.ibu),
                                beerStyleId: beer.style.beerStyleId,
                            }}
                            rowVersion={beer.rowVersion ?? undefined}
                            fieldErrors={actionData?.fieldErrors}
                            isSubmitting={navigation.state === 'submitting'}
                            submitLabel="Save changes"
                            submittingLabel="Saving…"
                        />
                    </div>
                </div>
            </div>
        </div>
    );
};

export default EditBeer;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
