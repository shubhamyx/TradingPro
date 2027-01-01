import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react';
import { apiFetch, refreshAccessToken, setAccessToken, type AuthResponse, type Me } from '../api/client';
import { AuthContext } from './authContext';

export function AuthProvider({ children }: { children: ReactNode }) {
    const [user, setUser] = useState<Me | null>(null);
    const [loading, setLoading] = useState(true);

    const loadMe = useCallback(async () => {
        setUser(await apiFetch<Me>('/api/me'));
    }, []);

    // On page load the in-memory token is gone, but the HttpOnly refresh cookie
    // may still be valid: try it, so a reload (F5) keeps you logged in.
    useEffect(() => {
        const restore = async () => {
            try {
                if (await refreshAccessToken()) await loadMe();
            } catch {
                setUser(null);
            } finally {
                setLoading(false);
            }
        };
        void restore();
    }, [loadMe]);

    const login = useCallback(
        async (email: string, password: string) => {
            const res = await apiFetch<AuthResponse>('/api/auth/login', 'POST', { email, password });
            setAccessToken(res.accessToken);
            await loadMe();
        },
        [loadMe],
    );

    const register = useCallback(
        async (email: string, password: string, fullName: string) => {
            const res = await apiFetch<AuthResponse>('/api/auth/register', 'POST', { email, password, fullName });
            setAccessToken(res.accessToken);
            await loadMe();
        },
        [loadMe],
    );

    const logout = useCallback(async () => {
        try {
            await apiFetch<void>('/api/auth/logout', 'POST');
        } finally {
            setAccessToken(null);
            setUser(null);
        }
    }, []);

    // useMemo: only create a new value object when something actually changed,
    // so components using useAuth() don't re-render for nothing.
    const value = useMemo(
        () => ({ user, loading, login, register, logout }),
        [user, loading, login, register, logout],
    );

    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
