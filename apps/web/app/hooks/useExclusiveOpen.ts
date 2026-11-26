import { useReducer } from 'react';

type ExclusiveOpenAction<Key extends string> = { type: 'TOGGLE'; key: Key } | { type: 'CLOSE_ALL' };

const exclusiveOpenReducer = <Key extends string>(
    open: Key | null,
    action: ExclusiveOpenAction<Key>,
): Key | null => {
    switch (action.type) {
        case 'TOGGLE':
            return open === action.key ? null : action.key;
        case 'CLOSE_ALL':
            return null;
    }
};

/**
 * State for a group of disclosures where at most one is open: opening one
 * closes the others, and toggling the open one closes it.
 */
export const useExclusiveOpen = <Key extends string>(initialOpen: Key | null = null) => {
    const [openKey, dispatch] = useReducer(exclusiveOpenReducer<Key>, initialOpen);

    return {
        isOpen: (key: Key) => openKey === key,
        toggle: (key: Key) => dispatch({ type: 'TOGGLE', key }),
        closeAll: () => dispatch({ type: 'CLOSE_ALL' }),
    };
};
