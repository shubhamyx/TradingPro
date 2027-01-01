import { useAuth } from '../auth/authContext';

export function DashboardPage() {
    const { user, logout } = useAuth();
    if (!user) return null;

    // en-IN formats as ₹10,00,000.00 (Indian digit grouping).
    const balance = new Intl.NumberFormat('en-IN', { style: 'currency', currency: user.currency }).format(user.balance);

    return (
        <main className="dashboard">
            <header>
                <h1>Welcome, {user.fullName}</h1>
                <button onClick={() => void logout()}>Log out</button>
            </header>
            <section className="card">
                <p className="label">Available balance</p>
                <p className="balance">{balance}</p>
                <p className="muted">
                    {user.email} · {user.roles.join(', ')}
                </p>
            </section>
        </main>
    );
}
