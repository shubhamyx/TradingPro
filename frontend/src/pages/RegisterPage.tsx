import { useState } from 'react';
import { Link, useNavigate } from 'react-router';
import { ApiError } from '../api/client';
import { useAuth } from '../auth/authContext';

export function RegisterPage() {
    const { register } = useAuth();
    const navigate = useNavigate();
    const [fullName, setFullName] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [errors, setErrors] = useState<string[]>([]);
    const [busy, setBusy] = useState(false);

    async function handleSubmit() {
        setErrors([]);
        setBusy(true);
        try {
            await register(email, password, fullName);
            navigate('/');
        } catch (err) {
            if (err instanceof ApiError) {
                // Field errors from FluentValidation / Identity, or the general message.
                setErrors(err.errors ? Object.values(err.errors).flat() : [err.message]);
            } else {
                setErrors(['Something went wrong.']);
            }
        } finally {
            setBusy(false);
        }
    }

    return (
        <main className="auth-page">
            <h1>Create account</h1>
            <form
                onSubmit={(e) => {
                    e.preventDefault();
                    void handleSubmit();
                }}
            >
                <label>
                    Full name
                    <input value={fullName} onChange={(e) => setFullName(e.target.value)} required />
                </label>
                <label>
                    Email
                    <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
                </label>
                <label>
                    Password
                    <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
                </label>
                {errors.length > 0 && (
                    <ul className="error">
                        {errors.map((msg) => (
                            <li key={msg}>{msg}</li>
                        ))}
                    </ul>
                )}
                <button disabled={busy}>{busy ? 'Creating...' : 'Register'}</button>
            </form>
            <p>
                Already have an account? <Link to="/login">Log in</Link>
            </p>
        </main>
    );
}
