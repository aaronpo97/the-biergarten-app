import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { confirmEmail, getUserAccount, login, register, updatePassword } from './auth.server';

const respond = (status: number, body: string) =>
    vi.stubGlobal(
        'fetch',
        vi.fn(async () => new Response(body, { status })),
    );

const requests = [
    ['Sign-in failed', () => login('user', 'password')],
    [
        'Registration failed',
        () =>
            register({
                username: 'user',
                firstName: 'First',
                lastName: 'Last',
                email: 'user@example.com',
                dateOfBirth: '2000-01-01',
                password: 'password',
            }),
    ],
    ['Confirmation failed', () => confirmEmail('token', 'access')],
    ['Request failed', () => updatePassword('access', 'old', 'new')],
    ['Failed to load account details', () => getUserAccount('access')],
] as const;

describe.each(requests)('API error: %s', (fallback, send) => {
    beforeEach(() => {
        vi.spyOn(console, 'warn').mockReturnValue();
    });

    afterEach(() => {
        vi.unstubAllGlobals();
        vi.restoreAllMocks();
    });

    it.each([
        ['a message', 409, { message: 'Username is taken.' }, 'Username is taken.'],
        [
            'validation errors',
            400,
            { message: 'Validation failed', errors: { Password: ['Too short.', 'Too weak.'] } },
            'Too short.',
        ],
        [
            'a validation problem document',
            400,
            { title: 'One or more validation errors occurred.', errors: { Email: ['Required.'] } },
            'Required.',
        ],
        [
            'empty validation errors',
            400,
            { message: 'Validation failed', errors: {} },
            'Validation failed',
        ],
    ])('throws the readable text of %s', async (_, status, body, expected) => {
        respond(status, JSON.stringify(body));

        await expect(send()).rejects.toThrow(new Error(expected));
        expect(console.warn).not.toHaveBeenCalled();
    });

    it.each([
        ['an empty body', 500, ''],
        ['an HTML page', 502, '<html><body>Bad Gateway</body></html>'],
        ['a bare problem document', 415, '{"title":"Unsupported Media Type","status":415}'],
        ['a JSON null', 500, 'null'],
        ['an empty message', 500, '{"message":""}'],
    ])('throws the fallback with the status for %s', async (_, status, body) => {
        respond(status, body);

        await expect(send()).rejects.toThrow(new Error(`${fallback} (${status})`));
        expect(console.warn).toHaveBeenCalledOnce();
    });
});
