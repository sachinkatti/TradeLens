import { useState, type FormEvent } from "react";
import { Link, Navigate, useLocation } from "react-router-dom";
import { getErrorMessage } from "../api/client";
import { useAuth } from "../auth/useAuth";

export default function LoginPage() {
    const { user, login } = useAuth();
    const location = useLocation();
    const from = (location.state as { from?: string } | null)?.from ?? "/";

    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const [busy, setBusy] = useState(false);

    if (user) return <Navigate to={from} replace />;   // already signed in

    const submit = async (e: FormEvent) => {
        e.preventDefault();
        setError("");
        setBusy(true);
        try {
            await login(email.trim(), password);   // on success, `user` is set and we are redirected
        } catch (err) {
            setError(getErrorMessage(err));
            setBusy(false);
        }
    };

    return (
        <div className="auth-wrap">
            <div className="auth-card">
                <h1>TradeLens</h1>
                <span className="sub">Sign in to your account</span>

                <form className="auth-form" onSubmit={submit}>
                    <div className="field">
                        <label htmlFor="email">Email</label>
                        <input id="email" type="email" autoComplete="email" required value={email}
                            onChange={(e) => setEmail(e.target.value)} />
                    </div>

                    <div className="field">
                        <label htmlFor="password">Password</label>
                        <input id="password" type="password" autoComplete="current-password" required value={password}
                            onChange={(e) => setPassword(e.target.value)} />
                    </div>

                    {error && <p className="error">{error}</p>}

                    <button type="submit" className="btn btn-primary" disabled={busy}>
                        {busy ? "Signing in..." : "Sign in"}
                    </button>
                </form>

                <p className="auth-switch">
                    New here? <Link to="/register" className="link">Create an account</Link>
                </p>
            </div>
        </div>
    );
}