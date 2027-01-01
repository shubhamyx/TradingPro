import type { ReactNode } from 'react';
import { Navigate } from 'react-router';
import { useAuth } from './authContext';

// Wrap any page that needs login. Not logged in? Redirect to /login.
// (This is only for user experience. The REAL protection is [Authorize] on the API.)
export function ProtectedRoute({ children }: { children: ReactNode }) {
    const { user, loading } = useAuth();
    if (loading) return <p>Loading...</p>;
    if (!user) return <Navigate to="/login" replace />;
    return children;
}
