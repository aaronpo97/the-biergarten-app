import { showInfoToast } from '../../../components/ui/toast/toast';

export const requireLoggedIn = (loggedIn: boolean, message: string): boolean => {
    if (!loggedIn) {
        showInfoToast(message);
        return false;
    }
    return true;
};
