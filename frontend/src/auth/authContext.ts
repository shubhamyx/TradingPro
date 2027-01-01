import { createContext, useContext } from 'react';
import type { Me } from '../api/client';

// Context = a value any component can read without passing props down every level.
export type AuthState = {
    user: Me | null;
    loading: boolean;
    login: (email: string, password: string) => Promise<void>;
    register: (email: string, password: string, fullName: string) => Promise<void>;
    logout: () => Promise<void>;
};

export const AuthContext = createContext<AuthState | null>(null);

// A custom hook: components call useAuth() instead of useContext(AuthContext).
export function useAuth() {
    const ctx = useContext(AuthContext);
    if (!ctx) throw new Error('useAuth must be used inside <AuthProvider>');
    return ctx;
}
