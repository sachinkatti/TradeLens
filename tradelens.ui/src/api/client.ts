import axios, { type AxiosError, type InternalAxiosRequestConfig } from "axios";
import { authStorage } from "../auth/authStorage";
import type { AuthResponse } from "../types/auth";

const baseURL = import.meta.env.VITE_API_URL ?? "http://localhost:5207/api";

export const api = axios.create({
    baseURL,
    timeout: 90000,   // the first picks call downloads two NSE files
});

// A plain instance without interceptors, used only to refresh (avoids loops)
const plain = axios.create({ baseURL, timeout: 30000 });

// 1. Attach the access token to every request
api.interceptors.request.use((config) => {
    const token = authStorage.getAccessToken();
    if (token) config.headers.Authorization = `Bearer ${token}`;
    return config;
});

// 2. If the token has expired (401), refresh once and retry the request
let refreshPromise: Promise<string> | null = null;

async function refreshAccessToken(): Promise<string> {
    const refreshToken = authStorage.getRefreshToken();
    if (!refreshToken) throw new Error("No refresh token");

    const { data } = await plain.post<AuthResponse>("/auth/refresh", { refreshToken });
    authStorage.save(data);
    return data.accessToken;
}

const isAuthCall = (url?: string) =>
    !!url && /\/auth\/(login|register|refresh|logout)/.test(url);

api.interceptors.response.use(
    (response) => response,
    async (error: AxiosError) => {
        const original = error.config as (InternalAxiosRequestConfig & { _retry?: boolean }) | undefined;

        if (error.response?.status !== 401 || !original || original._retry || isAuthCall(original.url)) {
            return Promise.reject(error);
        }
        original._retry = true;

        try {
            // Only one refresh at a time: every waiting request shares the same one
            if (!refreshPromise) {
                refreshPromise = refreshAccessToken().finally(() => {
                    refreshPromise = null;
                });
            }
            const token = await refreshPromise;
            original.headers.Authorization = `Bearer ${token}`;
            return api(original);
        } catch (refreshError) {
            // The server said no: the session is really over
            if (axios.isAxiosError(refreshError) && refreshError.response) {
                authStorage.clear();
                window.dispatchEvent(new Event("auth:logout"));
            }
            return Promise.reject(refreshError);
        }
    }
);

interface ProblemBody {
    title?: string;
    detail?: string;
    message?: string;
    errors?: Record<string, string[]>;
}

export function getErrorMessage(error: unknown): string {
    if (axios.isAxiosError<ProblemBody>(error)) {
        if (!error.response) return "Cannot reach the server. Check that TradeLens.API is running.";

        const body = error.response.data;
        if (body?.errors) {
            const first = Object.values(body.errors).flat()[0];   // validation message from DataAnnotations
            if (first) return first;
        }
        if (body?.message) return body.message;
        if (body?.detail) return body.detail;
        if (body?.title) return body.title;

        if (error.response.status === 429) return "Too many requests. Please wait a minute and try again.";
        if (error.response.status === 401) return "Please sign in again.";
        return `Request failed (status ${error.response.status}).`;
    }
    if (error instanceof Error) return error.message;
    return "Something went wrong.";
}