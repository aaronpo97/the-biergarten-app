import { bearer, createFetchApi, failure } from '../../utils/api.server';

const fetchApi = createFetchApi('user');

/** The city a user shows as their location, as the public profile payload carries it. */
export interface ProfileLocation {
    cityId: string;
    cityName: string;
    stateProvinceName: string;
    stateProvinceCode: string;
    countryName: string;
    countryCode: string;
}

export interface PublicUserProfile {
    userAccountId: string;
    username: string;
    firstName: string;
    lastName: string;
    biography: string;
    avatarUrl: string;
    coverPhotoUrl: string;
    /** `null` when the user has set no location, which is the cue to render none. */
    location: ProfileLocation | null;
    createdAt: string;
    followerCount: number;
    followingCount: number;
}

export interface FollowedUser {
    userAccountId: string;
    username: string;
    firstName: string;
    lastName: string;
    avatarUrl: string;
    followedAt: string;
}

/**
 * Fetches the public-facing slice of a user account from the dedicated public-profile
 * endpoint, which never includes `email` or `dateOfBirth`. The endpoint is anonymous-accessible,
 * so `accessToken` is optional and only sent when the caller is signed in.
 */
export const getPublicUserProfile = async (
    userAccountId: string,
    accessToken?: string,
): Promise<PublicUserProfile | null> => {
    const res = await fetchApi(`/api/user/${encodeURIComponent(userAccountId)}/profile`, {
        headers: accessToken ? bearer(accessToken) : undefined,
    });

    if (res.status === 404) {
        return null;
    }

    if (!res.ok) {
        throw failure('load user profile', res);
    }

    const account: PublicUserProfile = await res.json();

    return {
        userAccountId: account.userAccountId,
        username: account.username,
        firstName: account.firstName,
        lastName: account.lastName,
        biography: account.biography,
        avatarUrl: account.avatarUrl,
        coverPhotoUrl: account.coverPhotoUrl,
        location: account.location,
        createdAt: account.createdAt,
        followerCount: account.followerCount,
        followingCount: account.followingCount,
    };
};

export const getFollowing = async (userAccountId: string): Promise<FollowedUser[]> => {
    const res = await fetchApi(`/api/user/${encodeURIComponent(userAccountId)}/following`);

    if (!res.ok) {
        throw failure('load followed users', res);
    }

    return res.json();
};

export const getFollowStatus = async (
    userAccountId: string,
    accessToken: string,
): Promise<boolean> => {
    const res = await fetchApi(`/api/user/${encodeURIComponent(userAccountId)}/follow-status`, {
        headers: bearer(accessToken),
    });

    if (!res.ok) {
        throw failure('load follow status', res);
    }

    const status: { isFollowing: boolean } = await res.json();
    return status.isFollowing;
};

export const setFollowing = async (
    userAccountId: string,
    shouldFollow: boolean,
    accessToken: string,
): Promise<void> => {
    const res = await fetchApi(`/api/user/${encodeURIComponent(userAccountId)}/follow`, {
        method: shouldFollow ? 'PUT' : 'DELETE',
        headers: bearer(accessToken),
    });

    if (!res.ok) {
        throw failure(`${shouldFollow ? 'follow' : 'unfollow'} user`, res);
    }
};
