import { createContext } from "react";
import type { User } from "../types/auth";

export interface AuthContextValue {
    user: User | null;
    loading: boolean;   // true while we check for an existing session on page load
    login: (email: string, password: string) => Promise<void>;
    register: (fullName: string, email: string, password: string) => Promise<void>;
    logout: () => Promise<void>;
}

export const AuthContext = createContext<AuthContextValue | undefined>(undefined);