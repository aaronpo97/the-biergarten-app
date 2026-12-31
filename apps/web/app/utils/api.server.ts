import { data } from 'react-router';

export const API_BASE_URL = process.env.API_BASE_URL || 'http://localhost:8080';

export interface ApiResponse<T> {
    message: string;
    payload: T;
}

export const bearer = (accessToken: string) => ({ Authorization: `Bearer ${accessToken}` });

/** A `fetch` against the API that throws a 503 route error when the API is unreachable. */
export const createFetchApi =
    (service: 'beer' | 'brewery' | 'user') =>
    async (path: string, init?: RequestInit): Promise<Response> => {
        try {
            return await fetch(`${API_BASE_URL}${path}`, init);
        } catch {
            throw data(
                `The ${service} service is unreachable right now. Please try again in a moment.`,
                { status: 503, statusText: 'Service Unavailable' },
            );
        }
    };

/** The route error response for a request that the API rejected. */
export const failure = (what: string, res: Response) =>
    data(`Failed to ${what} (${res.status}).`, {
        status: res.status,
        statusText: res.statusText,
    });
