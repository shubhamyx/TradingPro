import { useState } from 'react';
import { Link, useNavigate } from 'react-router';
import { ApiError } from '../api/client';
import { useAuth } from '../auth/authContext';

export function LoginPage() {
    const { login } = useAuth();
    const navigate = useNavigate();
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState<string | null>(null);
    const [busy, setBusy] = useState(false);

    async function handleSubmit() {
        setError(null);
        setBusy(true);
        try {
            await login(email, password);
            navigate('/');
        } catch (err) {
            setError(err instanceof ApiError ? err.message : 'Something went wrong.');
        } finally {
            setBusy(false);
        }
    }

    return (
        <main className="auth-page">
            <h1>Log in</h1>
            <form
                onSubmit={(e) => {
                    e.preventDefault(); // stop the browser's full-page form submit
                    void handleSubmit();
                }}
            >
                <label>
                    Email
                    <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
                </label>
                <label>
                    Password
                    <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
                </label>
                {error && <p className="error">{error}</p>}
                <button disabled={busy}>{busy ? 'Logging in...' : 'Log in'}</button>
            </form>
            <p>
                No account? <Link to="/register">Register</Link>
            </p>
        </main>
    );
}
