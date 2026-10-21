import { useState, type FormEvent } from "react";
import { Link, Navigate } from "react-router-dom";
import { getErrorMessage } from "../api/client";
import { useAuth } from "../auth/useAuth";

export default function RegisterPage() {
    const { user, register } = useAuth();

    const [fullName, setFullName] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [confirm, setConfirm] = useState("");
    const [error, setError] = useState("");
    const [busy, setBusy] = useState(false);

    if (user) return <Navigate to="/" replace />;

    const submit = async (e: FormEvent) => {
        e.preventDefault();
        setError("");

        if (password !== confirm) {
            setError("The two passwords do not match.");
            return;
        }

        setBusy(true);
        try {
            await register(fullName.trim(), email.trim(), password);
        } catch (err) {
            setError(getErrorMessage(err));
            setBusy(false);
        }
    };

    return (
        <div className="auth-wrap">
            <div className="auth-card">
                <h1>TradeLens</h1>
                <span className="sub">Create your account</span>

                <form className="auth-form" onSubmit={submit}>
                    <div className="field">
                        <label htmlFor="fullName">Full name</label>
                        <input id="fullName" autoComplete="name" required maxLength={100} value={fullName}
                            onChange={(e) => setFullName(e.target.value)} />
                    </div>

                    <div className="field">
                        <label htmlFor="email">Email</label>
                        <input id="email" type="email" autoComplete="email" required value={email}
                            onChange={(e) => setEmail(e.target.value)} />
                    </div>

                    <div className="field">
                        <label htmlFor="password">Password</label>
                        <input id="password" type="password" autoComplete="new-password" required minLength={8}
                            value={password} onChange={(e) => setPassword(e.target.value)} />
                        <span className="hint">At least 8 characters, with an uppercase letter, a lowercase letter and a digit.</span>
                    </div>

                    <div className="field">
                        <label htmlFor="confirm">Confirm password</label>
                        <input id="confirm" type="password" autoComplete="new-password" required value={confirm}
                            onChange={(e) => setConfirm(e.target.value)} />
                    </div>

                    {error && <p className="error">{error}</p>}

                    <button type="submit" className="btn btn-primary" disabled={busy}>
                        {busy ? "Creating account..." : "Create account"}
                    </button>
                </form>

                <p className="auth-switch">
                    Already have an account? <Link to="/login" className="link">Sign in</Link>
                </p>
            </div>
        </div>
    );
}