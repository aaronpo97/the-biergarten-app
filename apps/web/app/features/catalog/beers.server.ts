import { data } from 'react-router';

const API_BASE_URL = process.env.API_BASE_URL || 'http://localhost:8080';

interface ApiResponse<T> {
    message: string;
    payload: T;
}

export interface BeerBrewery {
    breweryPostId: string;
    breweryName: string;
    cityName: string | null;
    stateProvinceName: string | null;
    countryName: string | null;
}

export interface BeerStyleSummary {
    beerStyleId: string;
    styleName: string;
}

export interface Beer {
    beerPostId: string;
    name: string;
    description: string;
    abv: number;
    ibu: number;
    postedById: string;
    postedByUsername: string;
    brewery: BeerBrewery;
    style: BeerStyleSummary;
    createdAt: string;
    updatedAt: string | null;
    /** Base64 concurrency token; send it back unchanged with an update. */
    rowVersion: string | null;
}

export interface BeerStyle {
    beerStyleId: string;
    styleName: string;
    description: string | null;
}

export interface BeerInput {
    name: string;
    description: string;
    abv: number;
    ibu: number;
    beerStyleId: string;
}

/**
 * An API rejection that the person can act on (invalid values, a missing brewery or style, a
 * beer they do not own, or a stale edit). Route actions show its message on the form; every
 * other failure throws a route error response instead.
 */
export class BeerMutationError extends Error {
    constructor(
        message: string,
        readonly status: number,
    ) {
        super(message);
        this.name = 'BeerMutationError';
    }
}

const MUTATION_ERROR_STATUSES = new Set([400, 403, 404, 409]);

const fetchApi = async (path: string, init?: RequestInit): Promise<Response> => {
    try {
        return await fetch(`${API_BASE_URL}${path}`, init);
    } catch {
        throw data('The beer service is unreachable right now. Please try again in a moment.', {
            status: 503,
            statusText: 'Service Unavailable',
        });
    }
};

const bearer = (accessToken: string) => ({ Authorization: `Bearer ${accessToken}` });

const failure = (what: string, res: Response) =>
    data(`Failed to ${what} (${res.status}).`, {
        status: res.status,
        statusText: res.statusText,
    });

/** Reads the API's message for a rejected mutation, or throws for any other failure. */
const mutationFailure = async (what: string, res: Response): Promise<never> => {
    if (!MUTATION_ERROR_STATUSES.has(res.status)) throw failure(what, res);

    let message = `Failed to ${what} (${res.status}).`;
    try {
        // A validation failure carries { errors: { Field: [messages] } }; the others a message.
        const body: { message?: string; errors?: Record<string, string[]> } = await res.json();
        const firstError = Object.values(body.errors ?? {}).flat()[0];
        message = firstError ?? body.message ?? message;
    } catch {
        // The body is not JSON; the status line above is the best message available.
    }
    throw new BeerMutationError(message, res.status);
};

export interface PageOptions {
    limit?: number;
    offset?: number;
}

const pageParams = ({ limit, offset }: PageOptions) => {
    const params = new URLSearchParams();
    if (limit !== undefined) params.set('limit', String(limit));
    if (offset !== undefined) params.set('offset', String(offset));
    return params;
};

/** Gets one page of the beers of all breweries, newest first. */
export const getBeers = async (page: PageOptions = {}): Promise<Beer[]> => {
    const res = await fetchApi(`/api/beer?${pageParams(page)}`);
    if (!res.ok) throw failure('load beers', res);

    const body: ApiResponse<Beer[]> = await res.json();
    return body.payload;
};

/** Gets one page of one brewery's beers, newest first, or null when the brewery does not exist. */
export const getBreweryBeers = async (
    breweryId: string,
    page: PageOptions = {},
): Promise<Beer[] | null> => {
    const res = await fetchApi(
        `/api/brewery/${encodeURIComponent(breweryId)}/beers?${pageParams(page)}`,
    );

    if (res.status === 404) return null;
    if (!res.ok) throw failure('load brewery beers', res);

    const body: ApiResponse<Beer[]> = await res.json();
    return body.payload;
};

export const getBeerById = async (id: string): Promise<Beer | null> => {
    const res = await fetchApi(`/api/beer/${encodeURIComponent(id)}`);

    if (res.status === 404) return null;
    if (!res.ok) throw failure('load beer', res);

    const body: ApiResponse<Beer> = await res.json();
    return body.payload;
};

export const getBeerStyles = async (): Promise<BeerStyle[]> => {
    const res = await fetchApi('/api/beer-style');
    if (!res.ok) throw failure('load beer styles', res);

    const body: ApiResponse<BeerStyle[]> = await res.json();
    return body.payload;
};

export const createBeer = async (
    breweryPostId: string,
    input: BeerInput,
    accessToken: string,
): Promise<Beer> => {
    const res = await fetchApi('/api/beer', {
        method: 'POST',
        headers: { ...bearer(accessToken), 'Content-Type': 'application/json' },
        body: JSON.stringify({ ...input, breweryPostId }),
    });
    if (!res.ok) return mutationFailure('create the beer', res);

    const body: ApiResponse<Beer> = await res.json();
    return body.payload;
};

export const updateBeer = async (
    beerPostId: string,
    rowVersion: string,
    input: BeerInput,
    accessToken: string,
): Promise<Beer> => {
    const res = await fetchApi(`/api/beer/${encodeURIComponent(beerPostId)}`, {
        method: 'PUT',
        headers: { ...bearer(accessToken), 'Content-Type': 'application/json' },
        body: JSON.stringify({ ...input, beerPostId, rowVersion }),
    });
    if (!res.ok) return mutationFailure('update the beer', res);

    const body: ApiResponse<Beer> = await res.json();
    return body.payload;
};

export const deleteBeer = async (beerPostId: string, accessToken: string): Promise<void> => {
    const res = await fetchApi(`/api/beer/${encodeURIComponent(beerPostId)}`, {
        method: 'DELETE',
        headers: bearer(accessToken),
    });
    if (!res.ok) await mutationFailure('delete the beer', res);
};
