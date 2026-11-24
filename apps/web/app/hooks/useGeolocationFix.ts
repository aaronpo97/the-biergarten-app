import { useCallback, useEffect, useState } from 'react';

export interface GeolocationFixResult {
    pending: boolean;
    request: () => void;
}

// onUnavailable covers both a browser with no geolocation support and the
// reader declining the prompt, since callers generally want the same fallback
// for either.
const useGeolocationFix = (
    onFix: (position: GeolocationPosition) => void,
    onUnavailable: () => void,
    options?: PositionOptions,
): GeolocationFixResult => {
    const [pending, setPending] = useState(true);

    // Split from `request`: `pending` already starts true, so the mount effect
    // below can resolve without a synchronous setState call in its body.
    const resolve = useCallback(() => {
        if (!navigator.geolocation) {
            Promise.resolve().then(() => {
                onUnavailable();
                setPending(false);
            });
            return;
        }

        navigator.geolocation.getCurrentPosition(
            (position) => {
                onFix(position);
                setPending(false);
            },
            () => {
                onUnavailable();
                setPending(false);
            },
            options,
        );
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    const request = useCallback(() => {
        setPending(true);
        resolve();
    }, [resolve]);

    useEffect(() => {
        resolve();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    return { pending, request };
};

export default useGeolocationFix;
