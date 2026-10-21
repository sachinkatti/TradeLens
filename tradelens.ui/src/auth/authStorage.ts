import type { AuthResponse } from "../types/auth";

const ACCESS_KEY = "tl_access";
const REFRESH_KEY = "tl_refresh";

const read = (key: string): string | null => {
    try {
        return localStorage.getItem(key);
    } catch {
        return null;   // storage can be blocked by browser settings
    }
};

const write = (key: string, value: string) => {
    try {
        localStorage.setItem(key, value);
    } catch {
        /* ignore */
    }
};

export const authStorage = {
    getAccessToken: () => read(ACCESS_KEY),
    getRefreshToken: () => read(REFRESH_KEY),

    save(response: AuthResponse) {
        write(ACCESS_KEY, response.accessToken);
        write(REFRESH_KEY, response.refreshToken);
    },

    clear() {
        try {
            localStorage.removeItem(ACCESS_KEY);
            localStorage.removeItem(REFRESH_KEY);
        } catch {
            /* ignore */
        }
    },
};