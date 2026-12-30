import { data, redirect, useNavigation } from 'react-router';
import RouteErrorState from '../../../components/ui/error/RouteErrorState';
import { requireAuth, setCookieHeaders } from '../../auth/auth.server';
import { useActionErrorToast } from '../../auth/hooks/useActionErrorToast';
import {
    BeerMutationError,
    deleteBeer,
    getBeerById,
    getBeerStyles,
    updateBeer,
} from '../beers.server';
import BeerForm from '../components/beers/form/BeerForm';
import BeerFormPage from '../components/beers/form/BeerFormPage';
import DeleteBeerSection from '../components/beers/form/DeleteBeerSection';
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

    if (form.get('intent') === 'delete') {
        try {
            await deleteBeer(params.id, auth.accessToken);
        } catch (err) {
            if (!(err instanceof BeerMutationError)) throw err;
            return data(
                { intent: 'delete' as const, error: err.message, fieldErrors: null },
                setCookieHeaders(setCookie),
            );
        }
        return redirect('/beers?deleted=1', setCookieHeaders(setCookie));
    }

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

    const isDeleting =
        navigation.state !== 'idle' && navigation.formData?.get('intent') === 'delete';
    const rejectedDelete = actionData && 'intent' in actionData ? actionData : null;
    const submitError = rejectedDelete ? null : actionData?.error;

    // The delete section reports its own rejection.
    useActionErrorToast(submitError);

    return (
        <BeerFormPage
            title="Edit beer"
            subtitle={beer.name}
            back={{ to: `/beers/${beer.beerPostId}`, label: `Back to ${beer.name}` }}
        >
            <div className="card bg-base-100 shadow-sm">
                <div className="card-body p-4">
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
                        error={submitError}
                        isSubmitting={navigation.state === 'submitting' && !isDeleting}
                        submitLabel="Save changes"
                        submittingLabel="Saving…"
                    />
                </div>
            </div>
            <DeleteBeerSection
                beerName={beer.name}
                isDeleting={isDeleting}
                rejection={rejectedDelete}
            />
        </BeerFormPage>
    );
};

export default EditBeer;

export const ErrorBoundary = ({ error }: Route.ErrorBoundaryProps) => (
    <RouteErrorState error={error} />
);
