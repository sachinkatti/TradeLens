import { useCallback, useEffect, useMemo, useState, type ReactNode } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { api } from "../api/client";
import type { AuthResponse, User } from "../types/auth";
import { AuthContext } from "./AuthContext";
import { authStorage } from "./authStorage";

export function AuthProvider({ children }: { children: ReactNode }) {
    const queryClient = useQueryClient();
    const [user, setUser] = useState<User | null>(null);
    const [loading, setLoading] = useState(true);

    // On page load: if a session is stored, ask the server who we are
    useEffect(() => {
        let cancelled = false;

        const restore = async () => {
            if (!authStorage.getRefreshToken()) {
                setLoading(false);
                return;
            }
            try {
                const { data } = await api.get<User>("/auth/me");
                if (!cancelled) setUser(data);
            } catch {
                /* not signed in; the interceptor already cleared a dead session */
            } finally {
                if (!cancelled) setLoading(false);
            }
        };

        restore();
        return () => {
            cancelled = true;
        };
    }, []);

    // The API client announces a dead session with this event
    useEffect(() => {
        const onLogout = () => {
            setUser(null);
            queryClient.clear();
        };
        window.addEventListener("auth:logout", onLogout);
        return () => window.removeEventListener("auth:logout", onLogout);
    }, [queryClient]);

    const login = useCallback(
        async (email: string, password: string) => {
            const { data } = await api.post<AuthResponse>("/auth/login", { email, password });
            queryClient.clear();   // never show data cached for a previous user
            authStorage.save(data);
            setUser(data.user);
        },
        [queryClient]
    );

    const register = useCallback(
        async (fullName: string, email: string, password: string) => {
            const { data } = await api.post<AuthResponse>("/auth/register", { fullName, email, password });
            queryClient.clear();
            authStorage.save(data);
            setUser(data.user);
        },
        [queryClient]
    );

    const logout = useCallback(async () => {
        const refreshToken = authStorage.getRefreshToken();
        try {
            if (refreshToken) await api.post("/auth/logout", { refreshToken });   // revoke it on the server
        } catch {
            /* even if this fails, we still sign out locally */
        }
        authStorage.clear();
        queryClient.clear();
        setUser(null);
    }, [queryClient]);

    const value = useMemo(
        () => ({ user, loading, login, register, logout }),
        [user, loading, login, register, logout]
    );

    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}