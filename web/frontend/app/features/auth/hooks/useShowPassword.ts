import { useState } from 'react';

export const useShowPassword = () => {
    const [shown, setShown] = useState(false);
    const toggle = () => setShown((value) => !value);

    return { shown, toggle };
};
