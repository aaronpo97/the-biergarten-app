import { data } from 'react-router';
import type { UserAccountDetails } from '../auth/auth.server';

/**
 * Loads the account fields that the settings forms start from. A failed fetch throws a 503 for
 * the route's error boundary, because blank fields would look like an account with no details.
 *
 * `headers` go on the thrown response so that a refreshed session cookie survives the failure.
 */
export const loadAccountDetails = async (
    fetchAccount: () => Promise<UserAccountDetails>,
    headers?: HeadersInit,
) => {
    try {
        const account = await fetchAccount();
        return {
            firstName: account.firstName,
            lastName: account.lastName,
            email: account.email,
            // Trim the backend's ISO datetime down to the yyyy-MM-dd a date input expects.
            dateOfBirth: account.dateOfBirth.slice(0, 10),
        };
    } catch (error) {
        console.error('Account page: failed to load account details.', error);
        throw data('We could not load your account details. Please try again in a moment.', {
            status: 503,
            statusText: 'Service Unavailable',
            headers,
        });
    }
};
