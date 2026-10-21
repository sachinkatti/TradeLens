import axios from "axios";

export const api = axios.create({
    baseURL: import.meta.env.VITE_API_URL ?? "http://localhost:5207/api",
    timeout: 90000,   // the first picks call downloads two NSE files
});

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
        return `Request failed (status ${error.response.status}).`;
    }
    if (error instanceof Error) return error.message;
    return "Something went wrong.";
}